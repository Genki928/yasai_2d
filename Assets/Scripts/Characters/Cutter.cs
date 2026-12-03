
using UnityEngine;

/// <summary>
/// キャベツの小さいカッター(Skill2)
/// ・生成後、launchDelay 秒のあいだ持ち主の周りに留まる
/// ・発射時、一番近い敵を探して一直線に飛ぶ
/// ・敵がいなければ fallbackDir へ飛ぶ
/// ・当たったら1ヒットで消える
/// </summary>
public class CabbageCutter : MonoBehaviour
{
    [SerializeField] float spinSpeed = 1080f;

    CharBase owner;
    int ownerId;
    Vector2 offset;
    Vector2 fallbackDir;
    int damage;
    float speed;
    float lifetime;
    float launchDelay;
    float searchRadius;

    float waitTimer = 0f;
    float flyTimer = 0f;
    bool launched = false;
    Vector2 velocity;

    public void Init(
        CharBase owner,
        Vector2 offset,
        Vector2 fallbackDir,
        int damage,
        float speed,
        float lifetime,
        float launchDelay,
        float searchRadius)
    {
        this.owner = owner;
        ownerId = owner.id;
        this.offset = offset;
        this.fallbackDir = fallbackDir.normalized;
        this.damage = damage;
        this.speed = speed;
        this.lifetime = lifetime;
        this.launchDelay = launchDelay;
        this.searchRadius = searchRadius;
    }

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);

        if (!launched)
        {
            if (owner != null)
                transform.position = owner.transform.position + (Vector3)offset;

            waitTimer += Time.deltaTime;

            if (waitTimer >= launchDelay)
                Launch();

            return;
        }

        // 一直線に飛ぶ
        transform.position += (Vector3)(velocity * Time.deltaTime);

        flyTimer += Time.deltaTime;

        if (flyTimer >= lifetime)
            Destroy(gameObject);
    }

    void Launch()
    {
        launched = true;

        // 敵がいなければ生成時の向きに飛ぶ
        Vector2 dir = fallbackDir;

        IBurst target = FindNearestEnemy();

        if (target != null)
        {
            // IBurstの実体はCharBaseを想定
            if (target is Component component)
            {
                Vector2 to =
                    (Vector2)component.transform.position -
                    (Vector2)transform.position;

                if (to.sqrMagnitude > 0.0001f)
                    dir = to.normalized;
            }
        }

        velocity = dir * speed;
    }

    /// <summary>
    /// 持ち主以外で一番近いIBurstを探す
    /// </summary>
    IBurst FindNearestEnemy()
    {
        IBurst nearest = null;
        float best = float.MaxValue;

        // シーン内のIBurstを持つComponentを検索
        foreach (var component in FindObjectsByType<MonoBehaviour>(
                     FindObjectsSortMode.None))
        {
            if (component is not IBurst target)
                continue;

            if (target.id == ownerId)
                continue;

            if (!component.isActiveAndEnabled)
                continue;

            float sqr =
                ((Vector2)component.transform.position -
                 (Vector2)transform.position).sqrMagnitude;

            if (searchRadius > 0f &&
                sqr > searchRadius * searchRadius)
                continue;

            if (sqr < best)
            {
                best = sqr;
                nearest = target;
            }
        }

        return nearest;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!launched) return;

        // IBurstを持っているか確認
        if (!other.TryGetComponent<IBurst>(out var target))
            return;

        // 持ち主・同じIDは無視
        if (target.id == ownerId)
            return;

        // ダメージ
        target.Damage(
            new(damage, DamageType.Soundable),
            ownerId
        );

        Destroy(gameObject);
    }
}
