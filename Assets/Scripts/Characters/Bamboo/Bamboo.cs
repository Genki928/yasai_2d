
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bamboo : CharBase
{
    [Header("◇Skill1")]
    [SerializeField] GameObject spear;
    [SerializeField] AudioClip spearSE;

    [Header("◇Skill2")]
    [SerializeField] GameObject wall;

    public Sprite bamboo_default;

    // 長押し検知
    [SerializeField] GameObject createPointPrefab;
    GameObject createPoint;
    [SerializeField] float MAX_DISTANCE = 1.0f;
    InputAction holdAction;
    float holdPer = 0.0f;
    [SerializeField] float DESTROY_TIME = 5.0f;

    [Header("◇地中潜行")]
    [SerializeField] float BURROW_DISTANCE = 2.5f;
    [SerializeField] float BURROW_DOWN_TIME = 0.35f;
    [SerializeField] float BURROW_WAIT_TIME = 0.25f;
    [SerializeField] float BURROW_UP_TIME = 0.35f;
    [SerializeField] AudioClip burrowSE;
    [SerializeField] AudioClip emergeSE;

    [Header("◇移動先の壁判定")]
    [SerializeField] float BURROW_CHECK_STEP = 0.05f;
    [SerializeField] float BURROW_CHECK_SIZE = 0.3f;

    [Header("◇潜行時の変化")]
    [SerializeField] float BURROW_SCALE_Y = 0.15f;
    [SerializeField] float EMERGE_SCALE_BONUS = 0.12f;

    [Header("◇潜行エフェクト")]
    [SerializeField] GameObject emergeEffect;
    [SerializeField] Vector2 effectOffset = Vector2.zero;

    [Header("◇出現時の土の破片")]
    [SerializeField] int debrisCount = 10;
    [SerializeField] float debrisSpeed = 3.5f;
    [SerializeField] float debrisLifeTime = 0.5f;
    [SerializeField] float debrisSize = 0.12f;
    [SerializeField] float debrisUpOffset = 0.15f;

    // 潜行中の無敵判定
    bool isBurrowing = false;

    // コライダー管理
    Collider2D[] myColliders;
    bool[] colliderStates;

    // 見た目専用オブジェクト
    Transform visualTransform;
    SpriteRenderer visualRenderer;

    // 破片用の画像
    Sprite debrisSprite;
    Texture2D debrisTexture;

    override protected void Start()
    {
        base.Start();

        sprite = GetComponent<SpriteRenderer>();

        if (bamboo_default == null && sprite != null)
            bamboo_default = sprite.sprite;

        // コライダーを取得して元の状態を保存
        myColliders = GetComponents<Collider2D>();
        colliderStates = new bool[myColliders.Length];

        for (int i = 0; i < myColliders.Length; i++)
        {
            colliderStates[i] = myColliders[i].enabled;
        }

        CreateBurrowVisual();
    }

    // 潜行中はダメージを受けない
    public override void Damage(Damage damage, int id)
    {
        if (isBurrowing)
            return;

        base.Damage(damage, id);
    }

    // 見た目専用オブジェクトを自動生成
    void CreateBurrowVisual()
    {
        if (sprite == null)
        {
            Debug.LogWarning("Bamboo: SpriteRendererが見つかりません。");
            return;
        }

        GameObject visual = new GameObject("Bamboo_BurrowVisual");

        visualTransform = visual.transform;
        visualTransform.SetParent(transform, false);
        visualTransform.localPosition = Vector3.zero;
        visualTransform.localRotation = Quaternion.identity;
        visualTransform.localScale = Vector3.one;

        visualRenderer = visual.AddComponent<SpriteRenderer>();

        SyncBurrowVisual();

        sprite.enabled = false;
        visualRenderer.enabled = true;
    }

    // 元のSpriteRendererの情報を見た目用に反映
    void SyncBurrowVisual()
    {
        if (sprite == null || visualRenderer == null)
            return;

        visualRenderer.sprite = sprite.sprite;
        visualRenderer.flipX = sprite.flipX;
        visualRenderer.flipY = sprite.flipY;

        visualRenderer.drawMode = sprite.drawMode;
        visualRenderer.size = sprite.size;

        visualRenderer.sortingLayerID = sprite.sortingLayerID;
        visualRenderer.sortingOrder = sprite.sortingOrder;

        visualRenderer.sharedMaterial = sprite.sharedMaterial;
        visualRenderer.maskInteraction = sprite.maskInteraction;
        visualRenderer.spriteSortPoint = sprite.spriteSortPoint;

        if (!isBurrowing)
        {
            visualRenderer.color = sprite.color;

            MaterialPropertyBlock mpb = new MaterialPropertyBlock();

            sprite.GetPropertyBlock(mpb);
            visualRenderer.SetPropertyBlock(mpb);
        }
    }

    override protected void Update()
    {
        base.Update();

        SyncBurrowVisual();

        if (createPoint == null || holdAction == null)
            return;

        holdPer = holdAction.GetTimeoutCompletionPercentage();

        var distance = holdPer * MAX_DISTANCE;

        createPoint.transform.position =
            transform.position + (Vector3)direction * distance;
    }

    public override void Move(InputAction.CallbackContext ctx)
    {
        vec = ctx.ReadValue<Vector2>();

        if (vec != Vector2.zero)
        {
            cursor_obj.Refresh(vec);

            if (holdPer == 0.0f)
                direction = vec;
        }
    }

    protected override void FixedUpdate()
    {
        if (can_control)
        {
            if (rigid == 0 && holdPer == 0.0f)
                rb.linearVelocity = vec * moveSpeed.Value;
            else
                rb.linearVelocity = Vector2.zero;
        }
        else if (burst >= max_burst)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    override public void Skill1(InputAction.CallbackContext ctx)
    {
        if (!CanUseSkill1 || !ctx.performed)
            return;

        if (spearSE != null)
            audioSource.PlayOneShot(spearSE);

        var angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90.0f;

        Vector2 pos = new(
            transform.position.x,
            transform.position.y + 0.5f
        );

        var obj = Instantiate(
            spear,
            pos,
            Quaternion.Euler(0.0f, 0.0f, angle)
        );

        StartCoroutine(obj.GetComponent<BambooSpear>().Spear(direction));

        obj.GetComponent<SimpleDamageArea>().Init(
            id,
            new(15, DamageType.Soundable),
            new(0.0f, 0.0f),
            0.5f,
            false
        );

        rigid += data.skill_1_rigid;
        cooltime[(int)SkillName.Skill1].SetCooltime();
    }

    override public void Skill2(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (!CanUseSkill2 || createPoint != null)
                return;

            holdAction = ctx.action;
            createPoint = Instantiate(createPointPrefab);
        }
        else if (ctx.canceled)
        {
            if (createPoint == null)
                return;

            StartCoroutine(CreateWall(createPoint.transform.position));

            Destroy(createPoint);

            createPoint = null;
            holdAction = null;

            rigid += data.skill_2_rigid;
            cooltime[(int)SkillName.Skill2].SetCooltime();

            holdPer = 0.0f;
        }
    }

    IEnumerator CreateWall(Vector3 center)
    {
        Vector3 perpendicular =
            new Vector3(-direction.y, direction.x).normalized;

        Destroy(
            Instantiate(wall, center, Quaternion.identity),
            DESTROY_TIME
        );

        yield return new WaitForSeconds(0.1f);

        for (int i = 1; i <= 2; i++)
        {
            Destroy(
                Instantiate(
                    wall,
                    center + perpendicular * 0.8f * i,
                    Quaternion.identity
                ),
                DESTROY_TIME
            );

            Destroy(
                Instantiate(
                    wall,
                    center - perpendicular * 0.8f * i,
                    Quaternion.identity
                ),
                DESTROY_TIME
            );

            if (emergeSE != null)
                audioSource.PlayOneShot(emergeSE);

            yield return new WaitForSeconds(0.1f);
        }
    }

    public override void Dash(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        if (!CanUseDash || isBurrowing)
            return;

        // ダッシュ開始時の方向を保存
        Vector2 burrowDirection = direction.normalized;

        if (burrowDirection == Vector2.zero)
            burrowDirection = Vector2.right;

        // 無敵ON
        isBurrowing = true;

        // ボタンを押した瞬間にコライダーを無効化
        for (int i = 0; i < myColliders.Length; i++)
        {
            myColliders[i].enabled = false;
        }

        cooltime[(int)SkillName.Dash].SetCooltime();

        StartCoroutine(Burrow(burrowDirection));
    }

    // 移動先にWallタグのオブジェクトがあるか確認
    bool IsWallAtPosition(Vector3 position, Vector2 checkSize)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            position,
            checkSize,
            0f
        );

        foreach (var hit in hits)
        {
            if (hit == null)
                continue;

            if (hit.transform.root == transform.root)
                continue;

            if (hit.CompareTag("Wall"))
                return true;
        }

        return false;
    }

    // 壁にぶつかる直前までの移動先を取得
    Vector3 GetBurrowDestination(
        Vector3 startPosition,
        Vector2 burrowDirection,
        Vector2 checkSize
    )
    {
        Vector3 lastSafePosition = startPosition;

        float step = Mathf.Max(BURROW_CHECK_STEP, 0.01f);

        for (float distance = step;
             distance <= BURROW_DISTANCE;
             distance += step)
        {
            Vector3 checkPosition = startPosition +
                (Vector3)(burrowDirection * distance);

            if (IsWallAtPosition(checkPosition, checkSize))
                break;

            lastSafePosition = checkPosition;
        }

        return lastSafePosition;
    }

    IEnumerator Burrow(Vector2 burrowDirection)
    {
        if (visualTransform == null || visualRenderer == null)
        {
            // 異常終了時はコライダーと無敵状態を復元
            RestoreColliders();
            isBurrowing = false;
            can_control = true;
            yield break;
        }

        can_control = false;

        rb.linearVelocity = Vector2.zero;

        if (burrowSE != null)
            audioSource.PlayOneShot(burrowSE);

        Collider2D myCollider = GetComponent<Collider2D>();

        Vector3 startPosition = transform.position;

        Vector3 originalScale = visualTransform.localScale;
        Vector3 originalLocalPosition = visualTransform.localPosition;
        Color originalColor = visualRenderer.color;

        Vector2 checkSize = Vector2.one * BURROW_CHECK_SIZE;

        if (myCollider != null)
        {
            checkSize = myCollider.bounds.size * BURROW_CHECK_SIZE;
        }

        Vector3 endPosition = GetBurrowDestination(
            startPosition,
            burrowDirection.normalized,
            checkSize
        );

        // 潜行開始
        float timer = 0f;

        while (timer < BURROW_DOWN_TIME)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / BURROW_DOWN_TIME);

            float scaleY = Mathf.Lerp(
                originalScale.y,
                originalScale.y * BURROW_SCALE_Y,
                t
            );

            visualTransform.localScale = new Vector3(
                originalScale.x,
                scaleY,
                originalScale.z
            );

            visualTransform.localPosition = originalLocalPosition;

            Color color = originalColor;
            color.a = Mathf.Lerp(originalColor.a, 0f, t);
            visualRenderer.color = color;

            yield return null;
        }

        visualRenderer.color = new Color(
            originalColor.r,
            originalColor.g,
            originalColor.b,
            0f
        );

        // 地中を移動
        transform.position = endPosition;

        // 地中で待機
        yield return new WaitForSeconds(BURROW_WAIT_TIME);

        if (emergeSE != null)
            audioSource.PlayOneShot(emergeSE);

        // 出現エフェクト
        if (emergeEffect != null)
        {
            Vector3 effectPosition =
                transform.position + (Vector3)effectOffset;

            Instantiate(
                emergeEffect,
                effectPosition,
                Quaternion.identity
            );
        }

        // 出現演出開始時にコライダーを復活
        RestoreColliders();

        // 出現開始
        timer = 0f;

        while (timer < BURROW_UP_TIME)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / BURROW_UP_TIME);

            float ease = 1f - Mathf.Pow(1f - t, 3f);

            float bonus = Mathf.Sin(t * Mathf.PI) * EMERGE_SCALE_BONUS;

            float scaleY = Mathf.Lerp(
                originalScale.y * BURROW_SCALE_Y,
                originalScale.y,
                ease
            );

            scaleY += originalScale.y * bonus;

            visualTransform.localScale = new Vector3(
                originalScale.x,
                scaleY,
                originalScale.z
            );

            visualTransform.localPosition = originalLocalPosition;

            Color color = originalColor;
            color.a = Mathf.Lerp(0f, originalColor.a, ease);
            visualRenderer.color = color;

            yield return null;
        }

        // 見た目を完全に元に戻す
        visualTransform.localScale = originalScale;
        visualTransform.localPosition = originalLocalPosition;
        visualRenderer.color = originalColor;

        rb.linearVelocity = Vector2.zero;

        // 操作を戻して無敵OFF
        can_control = true;
        isBurrowing = false;
    }

    // コライダーを元の状態に戻す
    void RestoreColliders()
    {
        if (myColliders == null || colliderStates == null)
            return;

        for (int i = 0; i < myColliders.Length; i++)
        {
            if (myColliders[i] != null)
                myColliders[i].enabled = colliderStates[i];
        }
    }

    public override Sprite GetDefaultImage()
    {
        return bamboo_default;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (debrisSprite != null)
            Destroy(debrisSprite);

        if (debrisTexture != null)
            Destroy(debrisTexture);
    }
}
