
using System.Collections;
using UnityEngine;

public class BambooSpear : MonoBehaviour
{
    [SerializeField] float SPEAR_SPEED = 0.1f;
    [SerializeField] float RETURN_TIME = 0.1f;

    Vector3 direction;

    void Update()
    {
        transform.position += direction * SPEAR_SPEED;
    }

    public IEnumerator Spear(Vector3 dir)
    {
        // 突き出す
        direction = dir;

        yield return new WaitForSeconds(0.15f);

        // 少しだけ引き戻す
        direction = new(-dir.x, -dir.y, dir.z);

        yield return new WaitForSeconds(RETURN_TIME);

        // 移動停止
        direction = Vector3.zero;
    }
}
