using UnityEngine;

//Unifies the touch & mouse click into one tap check so it can be used and tested on both platforms
public static class TapInput
{
    public static bool TryGetTap(out Vector2 screenPos, out int pointerId)
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                screenPos = touch.position;
                pointerId = touch.fingerId;
                return true;
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            screenPos = Input.mousePosition;
            pointerId = -1; // Mouse doesn't have a finger ID
            return true;
        }
        screenPos = default;
        pointerId = default;
        return false;
    }
}
