////using Const;
////using System;
////using System.Collections;
<<<<<<< HEAD
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
=======
////using System.Collections.Generic;
////using System.Linq;
////using UnityEngine;
>>>>>>> 96e7b6a (backã«ãƒãƒ£ãƒ¼ã‚¸ã‚’ä»˜ã‘ãŸ)
////using UnityEngine.InputSystem;
////using UnityEngine.SceneManagement;
////using UnityEngine.UI;

<<<<<<< HEAD
public class CharacterSelectManagerBase : MonoBehaviour
{
=======
////public class CharacterSelectManagerBase : MonoBehaviour
////{
>>>>>>> 96e7b6a (backã«ãƒãƒ£ãƒ¼ã‚¸ã‚’ä»˜ã‘ãŸ)
////    [Header("¥ Cursor")]
////    [SerializeField] protected GameObject cursorPrefab;
////    [SerializeField] protected List<Sprite> cursorSprite = new();
////    [SerializeField] protected List<IconSelecter> baseIcon = new();
<<<<<<< HEAD
    protected List<CursorData> cursor = new();
=======
////    protected List<CursorData> cursor = new();
>>>>>>> 96e7b6a (backã«ãƒãƒ£ãƒ¼ã‚¸ã‚’ä»˜ã‘ãŸ)
////    protected List<GameObject> cursorObj = new();

////    [Header("¥ UI")]
////    [SerializeField] protected List<Model> model = new();
////    [SerializeField] protected GameObject readyObj;

////    [Header("¥ Audio")]
////    [SerializeField] protected CharacterSelectAA audioAssets;
////    protected AudioSource audioSource;
////    protected bool isChangingScene = false; // “ñd‘JˆÚ–h~

////    [Header("¥ Signboard")]
////    //protected Signboard signboard;

<<<<<<< HEAD
////    // --- ’è” --- //
////    protected int PLAYER_COUNT = 1;
////    protected string NEXT_SCENE = "";

//    // Œˆ’è’†‚ÌƒvƒŒƒCƒ„[l”‚ª0l‚©
    public bool IsNoPlayerReady => cursor.Count(n => n.Interact) == 0;
    //    // --- ’è” --- //
    //    protected int PLAYER_COUNT = 1;
    //    protected string NEXT_SCENE = "";

    ////    protected virtual void Start()
    ////    {
    ////        audioSource = GetComponent<AudioSource>();
    ////        //signboard = GetComponent<Signboard>();

    ////        // ƒJ[ƒ\ƒ‹‚Ì‰Šúİ’è
    ////        for (int i = 0; i < PLAYER_COUNT; i++)
    ////        {
    ////            // ¶¬
    ////            cursorObj.Add(Instantiate(cursorPrefab));
    ////            cursorObj[i].GetComponent<SpriteRenderer>().sprite = cursorSprite[i];

    ////            // ˆÊ’u‚ÆQÆæ‚ğ•ÏX
    ////            cursorObj[i].transform.position = baseIcon[i].transform.position;
    ////            cursor.Add(new(baseIcon[i]));
    ////            Draw(i);
    ////        }
    ////    }

    ////    public bool GetReady(int id) { return cursor[id].Interact; }

    ////    protected virtual int Identification(InputAction.CallbackContext ctx)
    ////    {
    ////        // ¯•Ê
    ////        if (Gamepad.all[0] == ctx.control.device) return 0;
    ////        else return 1;
    ////    }

    ////    public virtual void Interact(InputAction.CallbackContext ctx)
    ////    {
    ////        // “ü—Í‚ğ^‚ÉØ‚è‘Ö‚¦‚é
    ////        var id = Identification(ctx);
    ////        if (signboard.GetOption(id)) return;

    ////        cursor[id].SetInteract(true);

    ////        // ƒJ[ƒ\ƒ‹‚Ì•`‰æ
    ////        Draw(id);
    ////        if (cursor.Count(n => n.Interact) == PLAYER_COUNT)
    ////        {
    ////            Ready(true);
    ////        }

    ////        // SE‚ÌÄ¶
    ////        audioSource.PlayOneShot(audioAssets.SelectSE);
    ////    }

    ////    public virtual void Cancel(InputAction.CallbackContext ctx)
    ////    {
    ////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
    ////        if (!ctx.performed) return;

    //<<<<<<< HEAD
    ////        // ‚¢‚¸‚ê‚ÌƒvƒŒƒCƒ„[‚àŒˆ’è’†‚¶‚á‚È‚¯‚ê‚ÎAƒ^ƒCƒgƒ‹‚Ö–ß‚é
    ////        if (cursor.Count(n => n.Interact) == 0)
    ////        {
    ////            StartCoroutine(WaitAndLoadScene(audioAssets.CancelSE, SceneName.TITLE));
    ////            return;
    ////        }
    //=======
    //        // ‚¢‚¸‚ê‚ÌƒvƒŒƒCƒ„[‚àŒˆ’è’†‚¶‚á‚È‚¯‚ê‚ÎAƒ^ƒCƒgƒ‹‚Ö–ß‚é
    //        if (cursor.Count(n => n.Interact) == 0)
    //        {
    //            //StartCoroutine(WaitAndLoadScene(audioAssets.CancelSE, SceneName.TITLE));
    //            return;
    //        }
    //>>>>>>> fd85422 (no message)

    ////        Ready(false);

    ////        // “ü—Í‚ğ‹U‚ÉØ‚è‘Ö‚¦‚é
    ////        var id = Identification(ctx);
    ////        cursor[id].SetInteract(false);

    ////        // ƒJ[ƒ\ƒ‹‚Ì•`‰æ
    ////        Draw(id);

    ////        // SE‚ÌÄ¶
    ////        audioSource.PlayOneShot(audioAssets.CancelSE);
    ////    }

    ////    public void CursorMoveRight(InputAction.CallbackContext ctx)
    ////    {
    ////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
    ////        if (!ctx.performed) return;

    ////        // Œˆ’è’†‚È‚ç’†’f
    ////        var id = Identification(ctx);
    ////        if (cursor[id].Interact) return;

    ////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
    ////        CursorMove(DIRECT.RIGHT, id);
    ////    }

    ////    public void CursorMoveLeft(InputAction.CallbackContext ctx)
    ////    {
    ////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
    ////        if (!ctx.performed) return;

    ////        // Œˆ’è’†‚È‚ç’†’f
    ////        var id = Identification(ctx);
    ////        if (cursor[id].Interact) return;

    ////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
    ////        CursorMove(DIRECT.LEFT, id);
    ////    }

    ////    public void CursorMoveUp(InputAction.CallbackContext ctx)
    ////    {
    ////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
    ////        if (!ctx.performed) return;

    ////        // Œˆ’è’†‚È‚ç’†’f
    ////        var id = Identification(ctx);
    ////        if (cursor[id].Interact) return;

    ////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
    ////        CursorMove(DIRECT.UP, id);
    ////    }

    ////    public void CursorMoveDown(InputAction.CallbackContext ctx)
    ////    {
    ////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
    ////        if (!ctx.performed) return;

    ////        // Œˆ’è’†‚È‚ç’†’f
    ////        var id = Identification(ctx);
    ////        if (cursor[id].Interact) return;

    ////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
    ////        CursorMove(DIRECT.DOWN, id);
    ////    }

    ////    protected void CursorMove(DIRECT direct, int id)
    ////    {
    ////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
    ////        var nextIcon = cursor[id].Icon.Icons[(int)direct];
    ////        cursorObj[id].transform.position = nextIcon.transform.position;

    ////        // ƒJ[ƒ\ƒ‹‚Ì•`‰æ
    ////        cursor[id].SetIcon(nextIcon);
    ////        Draw(id);

    ////        // SE‚ÌÄ¶
    ////        audioSource.PlayOneShot(audioAssets.CursorMoveSE);
    ////    }

    ////    protected virtual void Draw(int id)
    ////    {
    ////        // –¼‘O‚ğ•ÏX
    ////        model[id].name.text = cursor[id].Icon.CharacterData.Name;
    ////        model[id].skill1.text = cursor[id].Icon.CharacterData.Lore.skill1Name;
    ////        model[id].lore1.text = cursor[id].Icon.CharacterData.Lore.lore1;
    ////        model[id].skill2.text = cursor[id].Icon.CharacterData.Lore.skill2Name;
    ////        model[id].lore2.text = cursor[id].Icon.CharacterData.Lore.lore2;

    ////        // ‰æ‘œ‚ğ•ÏX
    ////        model[id].model.sprite = cursor[id].Icon.CharacterData.Sprite;
    ////        model[id].model.rectTransform.sizeDelta = cursor[id].Icon.CharacterData.Size;

    ////        // Œˆ’è’†‚©‚Ç‚¤‚©‚ÅA•ÏX‚·‚é‰æ‘œ‚ğØ‚è‘Ö‚¦‚é
    ////        var cur = cursor[id].Icon.CharacterData;
    ////        model[id].model.sprite = (cursor[id].Interact) ? cur.InteractedSprite : cur.Sprite;
    ////    }

    ////    protected IEnumerator WaitAndLoadScene(AudioClip clip, string sceneName)
    ////    {
    ////        audioSource.PlayOneShot(clip);
    ////        yield return new WaitForSeconds(clip.length);
    ////        SceneManager.LoadScene(sceneName);
    ////    }

    ////    protected void Ready(bool ready)
    ////    {
    ////        readyObj.SetActive(ready);
    ////    }

    protected class CursorData
    {
        // --- ƒvƒƒpƒeƒB --- //
        public IconSelecter Icon => icon;
        public bool Interact => interact;

        // --- ƒtƒB[ƒ‹ƒh --- //
        IconSelecter icon;
        bool interact = false;

        // --- ƒRƒ“ƒXƒgƒ‰ƒNƒ^ --- //
        public CursorData(IconSelecter baseIcon)
        {
            icon = baseIcon;
        }

        // --- ƒƒ\ƒbƒh --- //
        public void SetIcon(IconSelecter icon)
        {
            this.icon = icon;
        }

        public void SetInteract(bool interact)
        {
            this.interact = interact;
        }
    }
}
=======
//<<<<<<< HEAD
////    // --- ’è” --- //
////    protected int PLAYER_COUNT = 1;
////    protected string NEXT_SCENE = "";
//=======

//    // Œˆ’è’†‚ÌƒvƒŒƒCƒ„[l”‚ª0l‚©
//    public bool IsNoPlayerReady => cursor.Count(n => n.Interact) == 0;
//    // --- ’è” --- //
//    protected int PLAYER_COUNT = 1;
//    protected string NEXT_SCENE = "";
//>>>>>>> fd85422 (no message)

////    protected virtual void Start()
////    {
////        audioSource = GetComponent<AudioSource>();
////        //signboard = GetComponent<Signboard>();

////        // ƒJ[ƒ\ƒ‹‚Ì‰Šúİ’è
////        for (int i = 0; i < PLAYER_COUNT; i++)
////        {
////            // ¶¬
////            cursorObj.Add(Instantiate(cursorPrefab));
////            cursorObj[i].GetComponent<SpriteRenderer>().sprite = cursorSprite[i];

////            // ˆÊ’u‚ÆQÆæ‚ğ•ÏX
////            cursorObj[i].transform.position = baseIcon[i].transform.position;
////            cursor.Add(new(baseIcon[i]));
////            Draw(i);
////        }
////    }

////    public bool GetReady(int id) { return cursor[id].Interact; }

////    protected virtual int Identification(InputAction.CallbackContext ctx)
////    {
////        // ¯•Ê
////        if (Gamepad.all[0] == ctx.control.device) return 0;
////        else return 1;
////    }

////    public virtual void Interact(InputAction.CallbackContext ctx)
////    {
////        // “ü—Í‚ğ^‚ÉØ‚è‘Ö‚¦‚é
////        var id = Identification(ctx);
////        if (signboard.GetOption(id)) return;

////        cursor[id].SetInteract(true);

////        // ƒJ[ƒ\ƒ‹‚Ì•`‰æ
////        Draw(id);
////        if (cursor.Count(n => n.Interact) == PLAYER_COUNT)
////        {
////            Ready(true);
////        }

////        // SE‚ÌÄ¶
////        audioSource.PlayOneShot(audioAssets.SelectSE);
////    }

////    public virtual void Cancel(InputAction.CallbackContext ctx)
////    {
////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
////        if (!ctx.performed) return;

//<<<<<<< HEAD
////        // ‚¢‚¸‚ê‚ÌƒvƒŒƒCƒ„[‚àŒˆ’è’†‚¶‚á‚È‚¯‚ê‚ÎAƒ^ƒCƒgƒ‹‚Ö–ß‚é
////        if (cursor.Count(n => n.Interact) == 0)
////        {
////            StartCoroutine(WaitAndLoadScene(audioAssets.CancelSE, SceneName.TITLE));
////            return;
////        }
//=======
//        // ‚¢‚¸‚ê‚ÌƒvƒŒƒCƒ„[‚àŒˆ’è’†‚¶‚á‚È‚¯‚ê‚ÎAƒ^ƒCƒgƒ‹‚Ö–ß‚é
//        if (cursor.Count(n => n.Interact) == 0)
//        {
//            //StartCoroutine(WaitAndLoadScene(audioAssets.CancelSE, SceneName.TITLE));
//            return;
//        }
//>>>>>>> fd85422 (no message)

////        Ready(false);

////        // “ü—Í‚ğ‹U‚ÉØ‚è‘Ö‚¦‚é
////        var id = Identification(ctx);
////        cursor[id].SetInteract(false);

////        // ƒJ[ƒ\ƒ‹‚Ì•`‰æ
////        Draw(id);

////        // SE‚ÌÄ¶
////        audioSource.PlayOneShot(audioAssets.CancelSE);
////    }

////    public void CursorMoveRight(InputAction.CallbackContext ctx)
////    {
////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
////        if (!ctx.performed) return;

////        // Œˆ’è’†‚È‚ç’†’f
////        var id = Identification(ctx);
////        if (cursor[id].Interact) return;

////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
////        CursorMove(DIRECT.RIGHT, id);
////    }

////    public void CursorMoveLeft(InputAction.CallbackContext ctx)
////    {
////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
////        if (!ctx.performed) return;

////        // Œˆ’è’†‚È‚ç’†’f
////        var id = Identification(ctx);
////        if (cursor[id].Interact) return;

////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
////        CursorMove(DIRECT.LEFT, id);
////    }

////    public void CursorMoveUp(InputAction.CallbackContext ctx)
////    {
////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
////        if (!ctx.performed) return;

////        // Œˆ’è’†‚È‚ç’†’f
////        var id = Identification(ctx);
////        if (cursor[id].Interact) return;

////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
////        CursorMove(DIRECT.UP, id);
////    }

////    public void CursorMoveDown(InputAction.CallbackContext ctx)
////    {
////        // “ü—Í’†‚¶‚á‚È‚¯‚ê‚Î’†’f
////        if (!ctx.performed) return;

////        // Œˆ’è’†‚È‚ç’†’f
////        var id = Identification(ctx);
////        if (cursor[id].Interact) return;

////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
////        CursorMove(DIRECT.DOWN, id);
////    }

////    protected void CursorMove(DIRECT direct, int id)
////    {
////        // ƒJ[ƒ\ƒ‹‚ğˆÚ“®
////        var nextIcon = cursor[id].Icon.Icons[(int)direct];
////        cursorObj[id].transform.position = nextIcon.transform.position;

////        // ƒJ[ƒ\ƒ‹‚Ì•`‰æ
////        cursor[id].SetIcon(nextIcon);
////        Draw(id);

////        // SE‚ÌÄ¶
////        audioSource.PlayOneShot(audioAssets.CursorMoveSE);
////    }

////    protected virtual void Draw(int id)
////    {
////        // –¼‘O‚ğ•ÏX
////        model[id].name.text = cursor[id].Icon.CharacterData.Name;
////        model[id].skill1.text = cursor[id].Icon.CharacterData.Lore.skill1Name;
////        model[id].lore1.text = cursor[id].Icon.CharacterData.Lore.lore1;
////        model[id].skill2.text = cursor[id].Icon.CharacterData.Lore.skill2Name;
////        model[id].lore2.text = cursor[id].Icon.CharacterData.Lore.lore2;

////        // ‰æ‘œ‚ğ•ÏX
////        model[id].model.sprite = cursor[id].Icon.CharacterData.Sprite;
////        model[id].model.rectTransform.sizeDelta = cursor[id].Icon.CharacterData.Size;

////        // Œˆ’è’†‚©‚Ç‚¤‚©‚ÅA•ÏX‚·‚é‰æ‘œ‚ğØ‚è‘Ö‚¦‚é
////        var cur = cursor[id].Icon.CharacterData;
////        model[id].model.sprite = (cursor[id].Interact) ? cur.InteractedSprite : cur.Sprite;
////    }

////    protected IEnumerator WaitAndLoadScene(AudioClip clip, string sceneName)
////    {
////        audioSource.PlayOneShot(clip);
////        yield return new WaitForSeconds(clip.length);
////        SceneManager.LoadScene(sceneName);
////    }

////    protected void Ready(bool ready)
////    {
////        readyObj.SetActive(ready);
////    }

////    protected class CursorData
////    {
////        // --- ƒvƒƒpƒeƒB --- //
////        public IconSelecter Icon => icon;
////        public bool Interact => interact;

////        // --- ƒtƒB[ƒ‹ƒh --- //
////        IconSelecter icon;
////        bool interact = false;

////        // --- ƒRƒ“ƒXƒgƒ‰ƒNƒ^ --- //
////        public CursorData(IconSelecter baseIcon)
////        {
////            icon = baseIcon;
////        }

////        // --- ƒƒ\ƒbƒh --- //
////        public void SetIcon(IconSelecter icon)
////        {
////            this.icon = icon;
////        }

////        public void SetInteract(bool interact)
////        {
////            this.interact = interact;
////        }
////    }
////}
>>>>>>> 96e7b6a (backã«ãƒãƒ£ãƒ¼ã‚¸ã‚’ä»˜ã‘ãŸ)
