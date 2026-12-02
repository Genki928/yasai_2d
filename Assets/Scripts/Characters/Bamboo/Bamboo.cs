using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bamboo : CharBase
{
    [SerializeField] GameObject spear;
    [SerializeField] GameObject wall;
    public Sprite bamboo_default;

    // 長押し検知
    [SerializeField] GameObject createPointPrefab;
    GameObject createPoint;
    [SerializeField] float MAX_DISTANCE = 1.0f;
    InputAction holdAction;      // このプレイヤー自身のスキル2アクション（Skill2で取得）
    float holdPer = 0.0f;
    [SerializeField] float DESTROY_TIME = 10.0f;

    override protected void Start()
    {
        base.Start();

        // 1と2の確認
        Debug.Log($"Bamboo default = {(bamboo_default == null ? "null" : bamboo_default.name)}");

        // 3の対策（他キャラと同じように代入しておく）
        sprite = GetComponent<SpriteRenderer>();

        // 未設定なら開始時の画像で代用
        if (bamboo_default == null && sprite != null)
            bamboo_default = sprite.sprite;
    }

    override protected void Update()
    {
        base.Update();

        // スキル2ボタンの長押しの取得、されていなければ中断
        if (createPoint == null || holdAction == null) return;

        // 壁を生成する位置の算出
        holdPer = holdAction.GetTimeoutCompletionPercentage();
        var distance = holdPer * MAX_DISTANCE;
        createPoint.transform.position = transform.position + (Vector3)direction * distance;
    }

    public override void Move(InputAction.CallbackContext ctx)
    {
        // ベクトルの取得
        vec = ctx.ReadValue<Vector2>();

        // 向きを保存
        if (vec != new Vector2(0, 0))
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
            // 硬直が無ければ移動
            if (rigid == 0 && holdPer == 0.0f)
                rb.linearVelocity = vec * moveSpeed.Value;
            // 硬直があれば移動不可
            else
                rb.linearVelocity = Vector2.zero;
        }
        else if (burst >= max_burst) rb.linearVelocity = Vector2.zero;
    }

    override public void Skill1(InputAction.CallbackContext ctx)
    {
        if (!CanUseSkill1 || !ctx.performed) return;

        // 生成
        var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90.0f;
        Vector2 pos = new(transform.position.x, transform.position.y + 0.5f);
        var obj = Instantiate(spear, pos, Quaternion.Euler(0.0f, 0.0f, angle));
        StartCoroutine(obj.GetComponent<BambooSpear>().Spear(direction));
        obj.GetComponent<SimpleDamageArea>().Init(id, new(15, DamageType.Soundable), new(0.0f, 0.0f), 0.5f, false);

        rigid += data.skill_1_rigid;
        cooltime[(int)SkillName.Skill1].SetCooltime();
    }

    override public void Skill2(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            // 使えない時と、二重生成は無視
            if (!CanUseSkill2 || createPoint != null) return;

            // 入力を受けたこのプレイヤー自身のアクションを使う
            holdAction = ctx.action;
            createPoint = Instantiate(createPointPrefab);
        }
        else if (ctx.canceled)
        {
            // 長押しが成立していなければ何もしない（createPointが無い時のエラー防止）
            if (createPoint == null) return;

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
        Vector3 perpendicular = new Vector3(-direction.y, direction.x).normalized;

        // 中央
        Destroy(Instantiate(wall, center, Quaternion.identity), DESTROY_TIME);
        yield return new WaitForSeconds(0.1f);

        // 左右に2個ずつ
        for (int i = 1; i <= 2; i++)
        {
            Destroy(Instantiate(wall, center + perpendicular * 0.8f * i, Quaternion.identity), DESTROY_TIME);
            Destroy(Instantiate(wall, center - perpendicular * 0.8f * i, Quaternion.identity), DESTROY_TIME);
            yield return new WaitForSeconds(0.1f);
        }
    }

    public override Sprite GetDefaultImage()
    {
        return bamboo_default;
    }
}