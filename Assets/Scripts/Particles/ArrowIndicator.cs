using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ArrowIndicator : MonoBehaviour
{
    [Header("プレイヤーIDごとの矢印画像（要素番号 = プレイヤーID）")]
    [SerializeField] private Sprite[] arrowSprites;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Init が呼ばれるまでは何も表示しない
        spriteRenderer.enabled = false;
    }

    /// <summary>発射主のIDを受け取って表示を切り替える</summary>
    public void SetOwner(int ownerId)
    {
        bool hasSprite =
            arrowSprites != null &&
            ownerId >= 0 &&
            ownerId < arrowSprites.Length &&
            arrowSprites[ownerId] != null;

        if (!hasSprite)
        {
            spriteRenderer.enabled = false;
            return;
        }

        spriteRenderer.sprite = arrowSprites[ownerId];
        spriteRenderer.enabled = true;
    }
}