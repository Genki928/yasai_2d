using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SelectCursor : MonoBehaviour
{
    public bool Interact => interact;
    public CharId SelectingCharacterID => icon.CharacterData.Id;
    Model model;
    IconSelecter icon;
    bool interact = false;
    [SerializeField] CharacterSelectAA audioAssets;
    AudioSource audioSource;
    int id;

    [Header("▼ Signboard")]
    GameObject signboard;
    bool isDisplaySignboard = false;

    public event Action<int> OnInteract;
    public event Action OnReady;
    public event Action OnCancel;
    public event Action OnMove;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        Draw();
    }

    public void Init(IconSelecter icon, Model model, GameObject signboard, int id)
    {
        this.icon = icon;
        transform.position = icon.transform.position;
        this.model = model;
        this.signboard = signboard;
        id = 0;
    }

    public void Select(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || isDisplaySignboard || interact) return;

        // 入力中じゃなければ中断
        //if (signboard.GetOption(id)) return;

        // 入力を真に切り替える
        OnInteract?.Invoke(id);
        interact = true;
        OnReady?.Invoke();

        // カーソルの描画
        Draw();

        // SEの再生
        audioSource.PlayOneShot(audioAssets.SelectSE);
    }

    public void Cancel(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        // 決定していなければキャンセル処理をしない
        if (!interact) return;

        // キャンセルイベント
        OnCancel?.Invoke();

        // 決定状態を解除
        interact = false;

        OnReady?.Invoke();

        // カーソルの描画
        Draw();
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
        Draw();
        OnMove?.Invoke();

        // SEの再生
        audioSource.PlayOneShot(audioAssets.CursorMoveSE);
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

    public void ToggleDoDisplaySignboard(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || interact) return;

        isDisplaySignboard = !isDisplaySignboard;
        signboard.gameObject.SetActive(isDisplaySignboard);
        audioSource.PlayOneShot(audioAssets.DisplaySignboardSE);
    }
}

[Serializable]
public class Model
{
    public Image model;
    public Text name;
    public Text skill1;
    public Text lore1;
    public Text skill2;
    public Text lore2;
}

public static class PVESelectedCharId
{
    public static CharId id = CharId.Corn;
}

public static class PlayerPick
{
    public static CharId[] pick = new CharId[2] { CharId.Corn, CharId.Corn };
}

public enum CharId
{
    Carrot = 0,
    RedPepper = 1,
    Leek = 2,
    Corn = 3,
    WaterMelon = 4,
    Mushroom = 5,
    Cabbage = 6,
    Bamboo = 7,
    random = 8,
}