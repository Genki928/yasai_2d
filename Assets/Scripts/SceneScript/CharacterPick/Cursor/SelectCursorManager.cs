using UnityEngine;
using UnityEngine.InputSystem;

public class SelectCursorManager : MonoBehaviour
{
    [SerializeField] GameObject cursorPrefab;
    [SerializeField] int PLAYER_COUNT = 1;

    void Start()
    {
        for (int i = 0; i < PLAYER_COUNT; i++)
        {
            PlayerInput cursor;
            cursor = PlayerInput.Instantiate(
                cursorPrefab,
                pairWithDevices: Gamepad.all[i]
            );
        }
    }
}
