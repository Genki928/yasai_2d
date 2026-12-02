//////using Const;
//////using System;
//////using System.Collections;
//<<<<<<< HEAD
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;
//=======
//////using System.Collections.Generic;
//////using System.Linq;
//////using UnityEngine;
//>>>>>>> 96e7b6a (back縺ｫ繝√Ε繝ｼ繧ｸ繧剃ｻ倥￠縺・
//////using UnityEngine.InputSystem;
//////using UnityEngine.SceneManagement;
//////using UnityEngine.UI;

//<<<<<<< HEAD
//public class CharacterSelectManagerBase : MonoBehaviour
//{
//=======
//////public class CharacterSelectManagerBase : MonoBehaviour
//////{
//>>>>>>> 96e7b6a (back縺ｫ繝√Ε繝ｼ繧ｸ繧剃ｻ倥￠縺・
//////    [Header("▼ Cursor")]
//////    [SerializeField] protected GameObject cursorPrefab;
//////    [SerializeField] protected List<Sprite> cursorSprite = new();
//////    [SerializeField] protected List<IconSelecter> baseIcon = new();
//<<<<<<< HEAD
//    protected List<CursorData> cursor = new();
//=======
//////    protected List<CursorData> cursor = new();
//>>>>>>> 96e7b6a (back縺ｫ繝√Ε繝ｼ繧ｸ繧剃ｻ倥￠縺・
//////    protected List<GameObject> cursorObj = new();

//////    [Header("▼ UI")]
//////    [SerializeField] protected List<Model> model = new();
//////    [SerializeField] protected GameObject readyObj;

//////    [Header("▼ Audio")]
//////    [SerializeField] protected CharacterSelectAA audioAssets;
//////    protected AudioSource audioSource;
//////    protected bool isChangingScene = false; // 二重遷移防止

//////    [Header("▼ Signboard")]
//////    //protected Signboard signboard;

//<<<<<<< HEAD
//////    // --- 定数 --- //
//////    protected int PLAYER_COUNT = 1;
//////    protected string NEXT_SCENE = "";

////    // 決定中のプレイヤー人数が0人か
//    public bool IsNoPlayerReady => cursor.Count(n => n.Interact) == 0;
//    //    // --- 定数 --- //
//    //    protected int PLAYER_COUNT = 1;
//    //    protected string NEXT_SCENE = "";

//    ////    protected virtual void Start()
//    ////    {
//    ////        audioSource = GetComponent<AudioSource>();
//    ////        //signboard = GetComponent<Signboard>();

//    ////        // カーソルの初期設定
//    ////        for (int i = 0; i < PLAYER_COUNT; i++)
//    ////        {
//    ////            // 生成
//    ////            cursorObj.Add(Instantiate(cursorPrefab));
//    ////            cursorObj[i].GetComponent<SpriteRenderer>().sprite = cursorSprite[i];

//    ////            // 位置と参照先を変更
//    ////            cursorObj[i].transform.position = baseIcon[i].transform.position;
//    ////            cursor.Add(new(baseIcon[i]));
//    ////            Draw(i);
//    ////        }
//    ////    }

//    ////    public bool GetReady(int id) { return cursor[id].Interact; }

//    ////    protected virtual int Identification(InputAction.CallbackContext ctx)
//    ////    {
//    ////        // 識別
//    ////        if (Gamepad.all[0] == ctx.control.device) return 0;
//    ////        else return 1;
//    ////    }

//    ////    public virtual void Interact(InputAction.CallbackContext ctx)
//    ////    {
//    ////        // 入力を真に切り替える
//    ////        var id = Identification(ctx);
//    ////        if (signboard.GetOption(id)) return;

//    ////        cursor[id].SetInteract(true);

//    ////        // カーソルの描画
//    ////        Draw(id);
//    ////        if (cursor.Count(n => n.Interact) == PLAYER_COUNT)
//    ////        {
//    ////            Ready(true);
//    ////        }

//    ////        // SEの再生
//    ////        audioSource.PlayOneShot(audioAssets.SelectSE);
//    ////    }

//    ////    public virtual void Cancel(InputAction.CallbackContext ctx)
//    ////    {
//    ////        // 入力中じゃなければ中断
//    ////        if (!ctx.performed) return;

//    //<<<<<<< HEAD
//    ////        // いずれのプレイヤーも決定中じゃなければ、タイトルへ戻る
//    ////        if (cursor.Count(n => n.Interact) == 0)
//    ////        {
//    ////            StartCoroutine(WaitAndLoadScene(audioAssets.CancelSE, SceneName.TITLE));
//    ////            return;
//    ////        }
//    //=======
//    //        // いずれのプレイヤーも決定中じゃなければ、タイトルへ戻る
//    //        if (cursor.Count(n => n.Interact) == 0)
//    //        {
//    //            //StartCoroutine(WaitAndLoadScene(audioAssets.CancelSE, SceneName.TITLE));
//    //            return;
//    //        }
//    //>>>>>>> fd85422 (no message)

//    ////        Ready(false);

//    ////        // 入力を偽に切り替える
//    ////        var id = Identification(ctx);
//    ////        cursor[id].SetInteract(false);

//    ////        // カーソルの描画
//    ////        Draw(id);

//    ////        // SEの再生
//    ////        audioSource.PlayOneShot(audioAssets.CancelSE);
//    ////    }

//    ////    public void CursorMoveRight(InputAction.CallbackContext ctx)
//    ////    {
//    ////        // 入力中じゃなければ中断
//    ////        if (!ctx.performed) return;

//    ////        // 決定中なら中断
//    ////        var id = Identification(ctx);
//    ////        if (cursor[id].Interact) return;

//    ////        // カーソルを移動
//    ////        CursorMove(DIRECT.RIGHT, id);
//    ////    }

//    ////    public void CursorMoveLeft(InputAction.CallbackContext ctx)
//    ////    {
//    ////        // 入力中じゃなければ中断
//    ////        if (!ctx.performed) return;

//    ////        // 決定中なら中断
//    ////        var id = Identification(ctx);
//    ////        if (cursor[id].Interact) return;

//    ////        // カーソルを移動
//    ////        CursorMove(DIRECT.LEFT, id);
//    ////    }

//    ////    public void CursorMoveUp(InputAction.CallbackContext ctx)
//    ////    {
//    ////        // 入力中じゃなければ中断
//    ////        if (!ctx.performed) return;

//    ////        // 決定中なら中断
//    ////        var id = Identification(ctx);
//    ////        if (cursor[id].Interact) return;

//    ////        // カーソルを移動
//    ////        CursorMove(DIRECT.UP, id);
//    ////    }

//    ////    public void CursorMoveDown(InputAction.CallbackContext ctx)
//    ////    {
//    ////        // 入力中じゃなければ中断
//    ////        if (!ctx.performed) return;

//    ////        // 決定中なら中断
//    ////        var id = Identification(ctx);
//    ////        if (cursor[id].Interact) return;

//    ////        // カーソルを移動
//    ////        CursorMove(DIRECT.DOWN, id);
//    ////    }

//    ////    protected void CursorMove(DIRECT direct, int id)
//    ////    {
//    ////        // カーソルを移動
//    ////        var nextIcon = cursor[id].Icon.Icons[(int)direct];
//    ////        cursorObj[id].transform.position = nextIcon.transform.position;

//    ////        // カーソルの描画
//    ////        cursor[id].SetIcon(nextIcon);
//    ////        Draw(id);

//    ////        // SEの再生
//    ////        audioSource.PlayOneShot(audioAssets.CursorMoveSE);
//    ////    }

//    ////    protected virtual void Draw(int id)
//    ////    {
//    ////        // 名前を変更
//    ////        model[id].name.text = cursor[id].Icon.CharacterData.Name;
//    ////        model[id].skill1.text = cursor[id].Icon.CharacterData.Lore.skill1Name;
//    ////        model[id].lore1.text = cursor[id].Icon.CharacterData.Lore.lore1;
//    ////        model[id].skill2.text = cursor[id].Icon.CharacterData.Lore.skill2Name;
//    ////        model[id].lore2.text = cursor[id].Icon.CharacterData.Lore.lore2;

//    ////        // 画像を変更
//    ////        model[id].model.sprite = cursor[id].Icon.CharacterData.Sprite;
//    ////        model[id].model.rectTransform.sizeDelta = cursor[id].Icon.CharacterData.Size;

//    ////        // 決定中かどうかで、変更する画像を切り替える
//    ////        var cur = cursor[id].Icon.CharacterData;
//    ////        model[id].model.sprite = (cursor[id].Interact) ? cur.InteractedSprite : cur.Sprite;
//    ////    }

//    ////    protected IEnumerator WaitAndLoadScene(AudioClip clip, string sceneName)
//    ////    {
//    ////        audioSource.PlayOneShot(clip);
//    ////        yield return new WaitForSeconds(clip.length);
//    ////        SceneManager.LoadScene(sceneName);
//    ////    }

//    ////    protected void Ready(bool ready)
//    ////    {
//    ////        readyObj.SetActive(ready);
//    ////    }

//    protected class CursorData
//    {
//        // --- プロパティ --- //
//        public IconSelecter Icon => icon;
//        public bool Interact => interact;

//        // --- フィールド --- //
//        IconSelecter icon;
//        bool interact = false;

//        // --- コンストラクタ --- //
//        public CursorData(IconSelecter baseIcon)
//        {
//            icon = baseIcon;
//        }

//        // --- メソッド --- //
//        public void SetIcon(IconSelecter icon)
//        {
//            this.icon = icon;
//        }

//        public void SetInteract(bool interact)
//        {
//            this.interact = interact;
//        }
//    }
//}
//=======
////<<<<<<< HEAD
//////    // --- 定数 --- //
//////    protected int PLAYER_COUNT = 1;
//////    protected string NEXT_SCENE = "";
////=======

////    // 決定中のプレイヤー人数が0人か
////    public bool IsNoPlayerReady => cursor.Count(n => n.Interact) == 0;
////    // --- 定数 --- //
////    protected int PLAYER_COUNT = 1;
////    protected string NEXT_SCENE = "";
////>>>>>>> fd85422 (no message)

//////    protected virtual void Start()
//////    {
//////        audioSource = GetComponent<AudioSource>();
//////        //signboard = GetComponent<Signboard>();

//////        // カーソルの初期設定
//////        for (int i = 0; i < PLAYER_COUNT; i++)
//////        {
//////            // 生成
//////            cursorObj.Add(Instantiate(cursorPrefab));
//////            cursorObj[i].GetComponent<SpriteRenderer>().sprite = cursorSprite[i];

//////            // 位置と参照先を変更
//////            cursorObj[i].transform.position = baseIcon[i].transform.position;
//////            cursor.Add(new(baseIcon[i]));
//////            Draw(i);
//////        }
//////    }

//////    public bool GetReady(int id) { return cursor[id].Interact; }

//////    protected virtual int Identification(InputAction.CallbackContext ctx)
//////    {
//////        // 識別
//////        if (Gamepad.all[0] == ctx.control.device) return 0;
//////        else return 1;
//////    }

//////    public virtual void Interact(InputAction.CallbackContext ctx)
//////    {
//////        // 入力を真に切り替える
//////        var id = Identification(ctx);
//////        if (signboard.GetOption(id)) return;

//////        cursor[id].SetInteract(true);

//////        // カーソルの描画
//////        Draw(id);
//////        if (cursor.Count(n => n.Interact) == PLAYER_COUNT)
//////        {
//////            Ready(true);
//////        }

//////        // SEの再生
//////        audioSource.PlayOneShot(audioAssets.SelectSE);
//////    }

//////    public virtual void Cancel(InputAction.CallbackContext ctx)
//////    {
//////        // 入力中じゃなければ中断
//////        if (!ctx.performed) return;

////<<<<<<< HEAD
//////        // いずれのプレイヤーも決定中じゃなければ、タイトルへ戻る
//////        if (cursor.Count(n => n.Interact) == 0)
//////        {
//////            StartCoroutine(WaitAndLoadScene(audioAssets.CancelSE, SceneName.TITLE));
//////            return;
//////        }
////=======
////        // いずれのプレイヤーも決定中じゃなければ、タイトルへ戻る
////        if (cursor.Count(n => n.Interact) == 0)
////        {
////            //StartCoroutine(WaitAndLoadScene(audioAssets.CancelSE, SceneName.TITLE));
////            return;
////        }
////>>>>>>> fd85422 (no message)

//////        Ready(false);

//////        // 入力を偽に切り替える
//////        var id = Identification(ctx);
//////        cursor[id].SetInteract(false);

//////        // カーソルの描画
//////        Draw(id);

//////        // SEの再生
//////        audioSource.PlayOneShot(audioAssets.CancelSE);
//////    }

//////    public void CursorMoveRight(InputAction.CallbackContext ctx)
//////    {
//////        // 入力中じゃなければ中断
//////        if (!ctx.performed) return;

//////        // 決定中なら中断
//////        var id = Identification(ctx);
//////        if (cursor[id].Interact) return;

//////        // カーソルを移動
//////        CursorMove(DIRECT.RIGHT, id);
//////    }

//////    public void CursorMoveLeft(InputAction.CallbackContext ctx)
//////    {
//////        // 入力中じゃなければ中断
//////        if (!ctx.performed) return;

//////        // 決定中なら中断
//////        var id = Identification(ctx);
//////        if (cursor[id].Interact) return;

//////        // カーソルを移動
//////        CursorMove(DIRECT.LEFT, id);
//////    }

//////    public void CursorMoveUp(InputAction.CallbackContext ctx)
//////    {
//////        // 入力中じゃなければ中断
//////        if (!ctx.performed) return;

//////        // 決定中なら中断
//////        var id = Identification(ctx);
//////        if (cursor[id].Interact) return;

//////        // カーソルを移動
//////        CursorMove(DIRECT.UP, id);
//////    }

//////    public void CursorMoveDown(InputAction.CallbackContext ctx)
//////    {
//////        // 入力中じゃなければ中断
//////        if (!ctx.performed) return;

//////        // 決定中なら中断
//////        var id = Identification(ctx);
//////        if (cursor[id].Interact) return;

//////        // カーソルを移動
//////        CursorMove(DIRECT.DOWN, id);
//////    }

//////    protected void CursorMove(DIRECT direct, int id)
//////    {
//////        // カーソルを移動
//////        var nextIcon = cursor[id].Icon.Icons[(int)direct];
//////        cursorObj[id].transform.position = nextIcon.transform.position;

//////        // カーソルの描画
//////        cursor[id].SetIcon(nextIcon);
//////        Draw(id);

//////        // SEの再生
//////        audioSource.PlayOneShot(audioAssets.CursorMoveSE);
//////    }

//////    protected virtual void Draw(int id)
//////    {
//////        // 名前を変更
//////        model[id].name.text = cursor[id].Icon.CharacterData.Name;
//////        model[id].skill1.text = cursor[id].Icon.CharacterData.Lore.skill1Name;
//////        model[id].lore1.text = cursor[id].Icon.CharacterData.Lore.lore1;
//////        model[id].skill2.text = cursor[id].Icon.CharacterData.Lore.skill2Name;
//////        model[id].lore2.text = cursor[id].Icon.CharacterData.Lore.lore2;

//////        // 画像を変更
//////        model[id].model.sprite = cursor[id].Icon.CharacterData.Sprite;
//////        model[id].model.rectTransform.sizeDelta = cursor[id].Icon.CharacterData.Size;

//////        // 決定中かどうかで、変更する画像を切り替える
//////        var cur = cursor[id].Icon.CharacterData;
//////        model[id].model.sprite = (cursor[id].Interact) ? cur.InteractedSprite : cur.Sprite;
//////    }

//////    protected IEnumerator WaitAndLoadScene(AudioClip clip, string sceneName)
//////    {
//////        audioSource.PlayOneShot(clip);
//////        yield return new WaitForSeconds(clip.length);
//////        SceneManager.LoadScene(sceneName);
//////    }

//////    protected void Ready(bool ready)
//////    {
//////        readyObj.SetActive(ready);
//////    }

//////    protected class CursorData
//////    {
//////        // --- プロパティ --- //
//////        public IconSelecter Icon => icon;
//////        public bool Interact => interact;

//////        // --- フィールド --- //
//////        IconSelecter icon;
//////        bool interact = false;

//////        // --- コンストラクタ --- //
//////        public CursorData(IconSelecter baseIcon)
//////        {
//////            icon = baseIcon;
//////        }

//////        // --- メソッド --- //
//////        public void SetIcon(IconSelecter icon)
//////        {
//////            this.icon = icon;
//////        }

//////        public void SetInteract(bool interact)
//////        {
//////            this.interact = interact;
//////        }
//////    }
//////}
//>>>>>>> 96e7b6a (back縺ｫ繝√Ε繝ｼ繧ｸ繧剃ｻ倥￠縺・
