using UnityEngine;

public class Bomb : MonoBehaviour
{
    int _id;
    Cooltime _cooltime;
    [SerializeField] SimpleDamageArea bomb;
    [SerializeField] SpriteRenderer _circleSpriteRenderer;   // Custom/SpriteFlash のマテリアルを設定しておく

    [Header("点滅設定")]
    [SerializeField] Color _blinkColor = Color.red;
    [SerializeField] float _blinkSpeed = 3.0f;      // 大きいほど速く点滅
    [SerializeField, Range(0f, 1f)] float _maxFlash = 0.7f;   // 一番赤くなる時の強さ

    [Header("膨張縮小設定")]
    [SerializeField] float _maxScaleRate = 1.2f;    // 一番大きくなる時の倍率（1.0で変化なし）

    static readonly int FlashColorId = Shader.PropertyToID("_FlashColor");
    static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

    MaterialPropertyBlock _mpb;
    Vector3 _baseScale;

    // 矢印（子）は大きさ・位置を固定する
    Transform _arrow;
    Vector3 _arrowBaseScale;
    Vector3 _arrowBasePos;

    bool _exploded;

    void Awake()
    {
        _mpb = new MaterialPropertyBlock();

        // 本体の元の大きさを保存
        _baseScale = transform.localScale;

        // 矢印の元の大きさと位置を保存
        var arrowComp = GetComponentInChildren<ArrowIndicator>(true);
        if (arrowComp != null)
        {
            _arrow = arrowComp.transform;
            _arrowBaseScale = _arrow.localScale;
            _arrowBasePos = _arrow.localPosition;
        }
    }

    void Update()
    {
        // 接触するまで赤く点滅しながら膨張縮小
        if (_exploded || _circleSpriteRenderer == null) return;

        float t = Mathf.PingPong(Time.time * _blinkSpeed, 1.0f);

        // 点滅
        _circleSpriteRenderer.GetPropertyBlock(_mpb);
        _mpb.SetColor(FlashColorId, _blinkColor);
        _mpb.SetFloat(FlashAmountId, t * _maxFlash);
        _circleSpriteRenderer.SetPropertyBlock(_mpb);

        // 膨張縮小（本体）
        float scale = Mathf.Lerp(1.0f, _maxScaleRate, t);
        transform.localScale = _baseScale * scale;

        // 矢印は逆の倍率を掛けて、見た目の大きさと位置を固定する
        if (_arrow != null)
        {
            _arrow.localScale = _arrowBaseScale / scale;
            _arrow.localPosition = _arrowBasePos / scale;
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // 二重発動防止
        if (_exploded) return;

        if (col.TryGetComponent<IBurst>(out var cb))
        {
            // オブジェクトが持つ識別idが、攻撃主（自分が持つid）と異なれば、
            if (cb.id != _id)
            {
                _exploded = true;

                // 爆発
                var damage = Instantiate(bomb, transform.position, Quaternion.identity);
                damage.Init(_id, new(30, DamageType.Soundable), new(0.0f, 0.0f), 0.0f, false, 0.5f);
                Destroy(gameObject);
            }
        }
    }

    public void Init(int id, Cooltime cooltime)
    {
        // 初期設定
        _id = id;
        _cooltime = cooltime;

        //子に設定している矢印にIDを伝える
        ArrowIndicator arrow = GetComponentInChildren<ArrowIndicator>(true);
        if (arrow != null)
            arrow.SetOwner(id);
    }
}