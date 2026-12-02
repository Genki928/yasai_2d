using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectCursor : MonoBehaviour
{
    public bool Interact => interact;
    public CharId SelectingCharacterID => icon.CharacterData.Id;
    [SerializeField] Model model;
    IconSelecter icon;
    bool interact = false;
    [SerializeField] CharacterSelectAA audioAssets;
    AudioSource audioSource;
    int id;

    [Header("▼ Signboard")]
    protected Signboard signboard;

    public event Action OnInteract;
    public event Action OnCancel;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Init(IconSelecter icon, int id)
    {
        this.icon = icon;
        transform.position = icon.transform.position;
        id = 0;
    }

    public void Select(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        // 入力中じゃなければ中断
        if (signboard.GetOption(id)) return;

        // 入力を真に切り替える
        OnInteract?.Invoke();
        interact = true;

        // カーソルの描画
        //Draw(id);

        // SEの再生
        audioSource.PlayOneShot(audioAssets.SelectSE);
    }

    public void Cancel(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 入力を偽に切り替える
        OnCancel?.Invoke();
        interact = false;

        // カーソルの描画
        //Draw();

        // SEの再生
        audioSource.PlayOneShot(audioAssets.CancelSE);
    }

    public void CursorMoveRight(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 決定中なら中断
        if (interact) return;

        // カーソルを移動
        CursorMove(DIRECT.RIGHT);
    }

    public void CursorMoveLeft(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 決定中なら中断
        if (interact) return;

        // カーソルを移動
        CursorMove(DIRECT.LEFT);
    }

    public void CursorMoveUp(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 決定中なら中断
        if (interact) return;

        // カーソルを移動
        CursorMove(DIRECT.UP);
    }

    public void CursorMoveDown(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 決定中なら中断
        if (interact) return;

        // カーソルを移動
        CursorMove(DIRECT.DOWN);
    }

    void CursorMove(DIRECT direct)
    {
        // カーソルを移動
        var nextIcon = icon.Icons[(int)direct];
        transform.position = nextIcon.transform.position;
        icon = nextIcon;

        // カーソルの描画
        //Draw();

        // SEの再生
        //audioSource.PlayOneShot(audioAssets.CursorMoveSE);
    }

    void Draw()
    {
        // 名前を変更
        model.name.text = icon.CharacterData.Name;
        model.skill1.text = icon.CharacterData.Lore.skill1Name;
        model.lore1.text = icon.CharacterData.Lore.lore1;
        model.skill2.text = icon.CharacterData.Lore.skill2Name;
        model.lore2.text = icon.CharacterData.Lore.lore2;

        // 画像を変更
        model.model.sprite = icon.CharacterData.Sprite;
        model.model.rectTransform.sizeDelta = icon.CharacterData.Size;

        // 決定中かどうかで、変更する画像を切り替える
        var cur = icon.CharacterData;
        model.model.sprite = (interact) ? cur.InteractedSprite : cur.Sprite;
    }
}