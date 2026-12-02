
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ChargeGauge : MonoBehaviour
{
    [Header("◇ゲージ設定")]
    [SerializeField] Image fillImage;

    [Header("◇チャージ設定")]
    [SerializeField] float chargeTime = 2.0f;

    // 270度 = 75%
    [SerializeField, Range(0f, 1f)]
    float targetCharge = 0.75f;

    [Header("◇キャラクターセレクト")]
    [SerializeField]
    CharacterSelectManagerBase selectManager;

    [Header("◇効果音")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip chargeSE;

    [Header("◇シーン設定")]
    [SerializeField] string nextSceneName;

    private float chargeValue = 0f;
    private bool isTransitioning = false;

    void Update()
    {
        if (isTransitioning) return;

        // プレイヤーが決定中なら入力を受け付けない
        if (selectManager != null &&
            !selectManager.IsNoPlayerReady)
        {
            chargeValue = 0f;
            fillImage.fillAmount = 0f;
            return;
        }

        // 入力チェック
        bool isPressed = IsChargeButtonPressed();

        if (isPressed)
        {
            // チャージ
            chargeValue += Time.deltaTime / chargeTime;

            chargeValue = Mathf.Clamp(
                chargeValue,
                0f,
                targetCharge
            );

            // ゲージに反映
            fillImage.fillAmount = chargeValue;

            // 270度到達
            if (chargeValue >= targetCharge)
            {
                StartCoroutine(PlaySEAndChangeScene());
            }
        }
        else
        {
            // ボタンを離したらリセット
            chargeValue = 0f;
            fillImage.fillAmount = 0f;
        }
    }

    // 入力判定
    bool IsChargeButtonPressed()
    {
        bool keyboardInput =
            Keyboard.current != null &&
            Keyboard.current.xKey.isPressed;

        bool gamepadInput = false;

        if (Gamepad.current != null)
        {
            gamepadInput =
                Gamepad.current.buttonEast.isPressed;
        }

        return keyboardInput || gamepadInput;
    }

    // 効果音再生後にシーン切り替え
    IEnumerator PlaySEAndChangeScene()
    {
        isTransitioning = true;

        // 効果音が設定されている場合のみ再生
        if (audioSource != null && chargeSE != null)
        {
            audioSource.PlayOneShot(chargeSE);

            yield return new WaitWhile(
                () => audioSource.isPlaying
            );
        }

        // シーン切り替え
        SceneManager.LoadScene(nextSceneName);
    }
}
