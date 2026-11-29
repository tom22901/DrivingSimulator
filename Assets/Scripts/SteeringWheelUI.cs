using UnityEngine;
using UnityEngine.EventSystems;

public class SteeringWheelUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("方向盘设置")]
    [Tooltip("单向最大旋转角度（例如 180 为半圈，540 为一圈半）")]
    public float maxSteeringAngle = 360f;
    [Tooltip("松手后的回正速度（度/秒）")]
    public float releaseSpeed = 400f;

    [Header("键盘设置")]
    [Tooltip("使用 A/D 时的转向速度（度/秒）")]
    public float keySteerSpeed = 240f;
    [Tooltip("是否同时支持左右方向键")]
    public bool includeArrowKeys = false;

    private RectTransform wheelRect;
    private float currentAngle = 0f;      // 当前累计旋转角度（左负右正）
    private float lastTouchAngle = 0f;    // 上一帧手指相对中心的角度
    private bool isHolding = false;       // 是否正在按住 UI 方向盘

    /// <summary>
    /// 对外输出的转向值，范围 [-1, 1]（左负右正，可直接传给车辆控制脚本）
    /// </summary>
    public float HorizontalInput => Mathf.Clamp(currentAngle / maxSteeringAngle, -1f, 1f);

    void Awake()
    {
        wheelRect = GetComponent<RectTransform>();
    }

    void Update()
    {
        float keyInput = GetKeyHorizontalInput();

        // 1. 优先响应 UI 拖动；未拖动时检测 A / D 键盘输入
        if (!isHolding && Mathf.Abs(keyInput) > 0.001f)
        {
            // keyInput < 0 (A键向左转 -> currentAngle 为负)
            // keyInput > 0 (D键向右转 -> currentAngle 为正)
            currentAngle += keyInput * keySteerSpeed * Time.deltaTime;
            currentAngle = Mathf.Clamp(currentAngle, -maxSteeringAngle, maxSteeringAngle);
            ApplyWheelRotation();
        }
        // 2. 既没有拖动方向盘，也没有按 A/D 时，平滑回正
        else if (!isHolding && Mathf.Abs(currentAngle) > 0.01f)
        {
            currentAngle = Mathf.MoveTowards(currentAngle, 0f, releaseSpeed * Time.deltaTime);
            ApplyWheelRotation();
        }
    }

    private float GetKeyHorizontalInput()
    {
        float input = 0f;
        bool leftPressed = Input.GetKey(KeyCode.A) || (includeArrowKeys && Input.GetKey(KeyCode.LeftArrow));
        bool rightPressed = Input.GetKey(KeyCode.D) || (includeArrowKeys && Input.GetKey(KeyCode.RightArrow));

        if (leftPressed) input -= 1f;
        if (rightPressed) input += 1f;

        return input;
    }

    private void ApplyWheelRotation()
    {
        // UI Z轴逆时针为正，顺时针向右转为负，因此传入 -currentAngle
        wheelRect.localEulerAngles = new Vector3(0f, 0f, -currentAngle);
    }

    // 手指/鼠标按下时触发
    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        lastTouchAngle = GetTouchAngle(eventData);
    }

    // 手指/鼠标拖动时持续触发
    public void OnDrag(PointerEventData eventData)
    {
        float newTouchAngle = GetTouchAngle(eventData);
        // 计算两帧之间的角度增量，DeltaAngle 可完美处理 180°/-180° 边界跳变
        float deltaAngle = Mathf.DeltaAngle(lastTouchAngle, newTouchAngle);

        // 累加旋转角度并限制最大转角（UI Z轴逆时针为正，顺时针向右转为负，因此减去 delta）
        currentAngle = Mathf.Clamp(currentAngle - deltaAngle, -maxSteeringAngle, maxSteeringAngle);
        ApplyWheelRotation();

        lastTouchAngle = newTouchAngle;
    }

    // 手指/鼠标抬起时触发
    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }

    // 计算触点相对于方向盘屏幕中心点的角度
    private float GetTouchAngle(PointerEventData eventData)
    {
        Vector2 wheelCenter = RectTransformUtility.WorldToScreenPoint(eventData.pressEventCamera, wheelRect.position);
        Vector2 dir = eventData.position - wheelCenter;
        return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    }
}