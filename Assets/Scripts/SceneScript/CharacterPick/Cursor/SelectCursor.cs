using UnityEngine;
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

    protected void CursorMove(DIRECT direct)
    {
        // カーソルを移動
        //var nextIcon = Icon.Icons[(int)direct];
        //transform.position = nextIcon.transform.position;

        //// カーソルの描画
        //SetIcon(nextIcon);
        //Draw(id);

        //// SEの再生
        //audioSource.PlayOneShot(audioAssets.CursorMoveSE);
    }
}