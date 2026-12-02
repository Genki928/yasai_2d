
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
    [SerializeField] SelectCursorManager selectManager;

    [Header("◇効果音")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip chargeSE;

    [Header("◇シーン設定")]
    [SerializeField] string nextSceneName;

    private float chargeValue = 0f;
    private bool isTransitioning = false;

    // キャンセル後、ボタンを離すまでチャージを禁止
    private bool waitForRelease = false;

    void Update()
    {
        if (isTransitioning) return;

        bool isPressed = IsChargeButtonPressed();

        // キャンセル操作を検知
        if (selectManager != null && selectManager.WasCanceled)
        {
            ResetGauge();

            // ボタンを離すまでチャージ禁止
            waitForRelease = true;

            selectManager.ResetCancelFlag();
        }

        // ボタンを離すまで待機
        if (waitForRelease)
        {
            if (!isPressed)
                waitForRelease = false;

            return;
        }

        // 2人とも決定していたらチャージ不可
        if (selectManager != null &&
            selectManager.IsAllPlayerReady)
        {
            ResetGauge();
            return;
        }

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
            ResetGauge();
        }
    }

    // ゲージをリセット
    void ResetGauge()
    {
        chargeValue = 0f;
        fillImage.fillAmount = 0f;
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
        // 二重実行防止
        if (isTransitioning) yield break;

        isTransitioning = true;

        // 効果音が設定されている場合のみ再生
        if (audioSource != null && chargeSE != null)
        {
            audioSource.PlayOneShot(chargeSE);

            // 効果音の長さだけ待機
            yield return new WaitForSeconds(chargeSE.length);
        }

        // シーン切り替え
        SceneManager.LoadScene(nextSceneName);
    }
}
