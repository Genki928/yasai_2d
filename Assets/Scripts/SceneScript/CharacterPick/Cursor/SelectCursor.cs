using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class SelectCursor : MonoBehaviour
{
    bool interact = false;

    public void CursorMoveRight(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 決定中なら中断
        if (interact) return;

        // カーソルを移動
        CursorMove(DIRECT.RIGHT, id);
    }

    public void CursorMoveLeft(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 決定中なら中断
        if (interact) return;

        // カーソルを移動
        CursorMove(DIRECT.LEFT, id);
    }

    public void CursorMoveUp(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 決定中なら中断
        if (interact) return;

        // カーソルを移動
        CursorMove(DIRECT.UP, id);
    }

    public void CursorMoveDown(InputAction.CallbackContext ctx)
    {
        // 入力中じゃなければ中断
        if (!ctx.performed) return;

        // 決定中なら中断
        if (interact) return;

        // カーソルを移動
        CursorMove(DIRECT.DOWN, id);
    }

    protected void CursorMove(DIRECT direct, int id)
    {
        // カーソルを移動
        var nextIcon = cursor[id].Icon.Icons[(int)direct];
        cursorObj[id].transform.position = nextIcon.transform.position;

        // カーソルの描画
        cursor[id].SetIcon(nextIcon);
        Draw(id);

        // SEの再生
        audioSource.PlayOneShot(audioAssets.CursorMoveSE);
    }
}