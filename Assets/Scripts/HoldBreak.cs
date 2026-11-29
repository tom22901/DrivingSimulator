using UnityEngine;
using UnityEngine.EventSystems;

public class HoldBreak : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private bool isHolding = false;

    public Control control;

    // 按下时触发一次
    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        control.footBrakeOn();
        Debug.Log("按钮按下");
    }

    // 松开时触发一次（即使移出按钮范围松开也会触发）
    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
        control.footBrakeOff();
        Debug.Log("按钮松开");
    }

    void Update()
    {
        // 持续按住时每帧执行
        if (isHolding)
        {
            // 在这里写持续按住的逻辑，例如移动、蓄力、连续射击
        }
    }
}
