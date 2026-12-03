
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectCursorManager : MonoBehaviour
{
    [Header("▼ Cursor")]
    [SerializeField] int PLAYER_COUNT = 2;
    [SerializeField] GameObject cursorPrefab;
    List<SelectCursor> cursorObj = new();

    [SerializeField] GameObject ui;
    [SerializeField] List<IconSelecter> firstIcon = new();
    [SerializeField] List<Model> model = new();
    [SerializeField] List<GameObject> signboard = new();
    [SerializeField] List<Sprite> sprite = new();
    [SerializeField] GameObject readyText;
    [SerializeField] Sprite mix;

    [Header("▼ Sound")]
    [SerializeField] CharacterSelectAA audioAssets;
    AudioSource audioSource;

    [SerializeField] string NEXT_SCENE = "";
    static readonly int FlashAmountID = Shader.PropertyToID("_FlashAmount");
    static readonly int FlashColorID = Shader.PropertyToID("_FlashColor");

    // 全員決定しているか
    public bool IsAllPlayerReady =>
        cursorObj.Count(x => x.Interact) == PLAYER_COUNT;

    // キャンセル操作を検知するフラグ
    public bool WasCanceled { get; private set; }
    [SerializeField] List<Image> targetImage = new();

    Material[] flashMaterial = new Material[2];
    float[] timer = new float[2];


    void Awake()
    {
        // 元のMaterialを複製
        for (int i = 0; i < PLAYER_COUNT; i++)
        {
            flashMaterial[i] = Instantiate(targetImage[i].material);
            targetImage[i].material = flashMaterial[i];
        }
    }

    void Start()
    {
        for (int i = 0; i < PLAYER_COUNT; i++)
        {
            // 生成
            PlayerInput cursor;
            cursor = PlayerInput.Instantiate(
                cursorPrefab,
                pairWithDevice: Gamepad.all[i]
            );

            // 初期アイコンの設定
            cursor.transform.SetParent(ui.transform, false);

            var sc = cursor.GetComponent<SelectCursor>();
            sc.Init(firstIcon[i], model[i], signboard[i], i);
            cursorObj.Add(sc);

            // イベント登録
            sc.OnInteract += InteractCheck;
            sc.OnCancel += CancelCheck;
            sc.OnReady += DisplayReady;
            sc.OnMove += CursorMove;

            cursor.GetComponent<Image>().sprite = sprite[i];
        }

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        for (int i = 0; i < PLAYER_COUNT; i++)
        {
            timer[i] = Mathf.Max(0.0f, timer[i] - Time.deltaTime);
            flashMaterial[i].SetFloat(FlashAmountID, timer[i]);
        }
    }

    void CursorMove()
    {   
        if (cursorObj[0].SelectingCharacterID == cursorObj[1].SelectingCharacterID)
        {
            cursorObj[0].GetComponent<Image>().enabled = false;
            cursorObj[1].GetComponent<Image>().sprite = mix;
        }
        else
        {
            cursorObj[0].GetComponent<Image>().enabled = true;
            cursorObj[1].GetComponent<Image>().sprite = sprite[1];
        }
    }

    void DisplayReady()
    {
        readyText.SetActive(
            cursorObj.Count(x => x.Interact) == PLAYER_COUNT
        );
    }

    void InteractCheck(int id)
    {
        Debug.Log(cursorObj[0].Interact + " / " + cursorObj[1].Interact);
        SetFlash(Color.white, 0.5f, id);
        if (cursorObj.Count(x => x.Interact) == PLAYER_COUNT)
        {
            if (PLAYER_COUNT == 2)
            {
                CharId[] num = new CharId[PLAYER_COUNT];

                for (int i = 0; i < PLAYER_COUNT; i++)
                {
                    // カーソルが対象としているアイコンからIDを取得
                    num[i] = cursorObj[i].SelectingCharacterID;

                    // ランダムなら抽選
                    if (num[i] == CharId.random)
                    {
                        num[i] = (CharId)Random.Range(
                            0,
                            (int)CharId.random
                        );
                    }
                }

                // スタティック変数に代入
                PlayerPick.pick = num;

                Debug.Log(num[0] + " / " + num[1]);

                // シーン切り替え
                StartCoroutine(
                    WaitAndLoadScene(audioAssets.SelectSE, NEXT_SCENE)
                );
            }
            else
            {
                CharId num;

                // カーソルが対象としているアイコンからIDを取得
                num = cursorObj[0].SelectingCharacterID;

                // ランダムなら抽選
                if (num == CharId.random)
                {
                    num = (CharId)Random.Range(
                        0,
                        (int)CharId.random
                    );

                }

                // スタティック変数に代入
                PVESelectedCharId.id = num;

                // シーン切り替え
                StartCoroutine(
                    WaitAndLoadScene(audioAssets.SelectSE, NEXT_SCENE)
                );
            }

            return;
        }
    }

    void CancelCheck()
    {
        // キャンセル操作を記録
        WasCanceled = true;

        // 誰も決定していなければSEを鳴らさない
        if (cursorObj.Count(x => x.Interact) == 0)
            return;

        // キャンセルSEを再生
        audioSource.PlayOneShot(audioAssets.CancelSE);
    }

    // キャンセルフラグをリセット
    public void ResetCancelFlag()
    {
        WasCanceled = false;
    }

    IEnumerator WaitAndLoadScene(AudioClip clip, string sceneName)
    {
        //audioSource.PlayOneShot(clip);

        yield return new WaitForSeconds(clip.length);

        SceneManager.LoadScene(sceneName);
    }
    private void SetFlash(Color color, float amount, int id)
    {
        if (flashMaterial == null) return;

        flashMaterial[id].SetColor(FlashColorID, color);
        flashMaterial[id].SetFloat(FlashAmountID, amount);
        timer[id] = amount;
    }
}
