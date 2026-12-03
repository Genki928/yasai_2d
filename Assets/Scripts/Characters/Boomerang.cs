
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// キャベツのブーメラン
/// ・一直線に飛んだあと、持ち主に向かって戻る
/// ・同じ相手には hitInterval 秒おきにヒット
/// </summary>
public class Boomerang : MonoBehaviour
{
    [SerializeField] float spinSpeed = 720f;
    [SerializeField] float catchRadius = 0.6f;
    [SerializeField] float returnSpeedMultiplier = 1.2f;

    CharBase owner;
    int ownerId;
    int damage;
    float hitInterval;
    float speed;
    float outDistance;
    Vector2 dir;

    float travelled = 0f;
    bool returning = false;

    // 相手ごとの次回ヒット可能時刻
    readonly Dictionary<IBurst, float> nextHitTime = new();

    public void Init(
        CharBase owner,
        Vector2 dir,
        int damage,
        float speed,
        float outDistance,
        float hitInterval)
    {
        this.owner = owner;
        ownerId = owner.id;
        this.dir = dir.normalized;
        this.damage = damage;
        this.speed = speed;
        this.outDistance = outDistance;
        this.hitInterval = hitInterval;
    }

    void Update()
    {
        if (owner == null)
        {
            Destroy(gameObject);
            return;
        }

        float step = speed * Time.deltaTime;

        if (!returning)
        {
            transform.position += (Vector3)(dir * step);
            travelled += step;

            if (travelled >= outDistance)
                returning = true;
        }
        else
        {
            Vector3 target = owner.transform.position;

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                step * returnSpeedMultiplier
            );

            if (Vector2.Distance(transform.position, target) <= catchRadius)
            {
                Destroy(gameObject);
                return;
            }
        }

        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        // IBurstを持っているか確認
        if (!other.TryGetComponent<IBurst>(out var target))
            return;

        // 持ち主・同じIDは無視
        if (target.id == ownerId)
            return;

        // 多段ヒット判定
        if (nextHitTime.TryGetValue(target, out float next)
            && Time.time < next)
            return;

        nextHitTime[target] = Time.time + hitInterval;

        // ダメージ
        target.Damage(
            new(damage, DamageType.Soundable),
            ownerId
        );
    }
}
