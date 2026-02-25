using UnityEngine;

public class ScreenWrap : MonoBehaviour
{
    void Update()
    {
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewportPos.x > 1) viewportPos.x = 0;
        if (viewportPos.x < 0) viewportPos.x = 1;
        if (viewportPos.y > 1) viewportPos.y = 0;
        if (viewportPos.y < 0) viewportPos.y = 1;

        transform.position = Camera.main.ViewportToWorldPoint(viewportPos);
    }
}