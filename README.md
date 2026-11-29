# DrivingSimulator
Simulate operations such as starting, shifting gears, braking, and steering in a manual-transmission vehicle.

## 软件截图  
<img width="769" height="415" alt="截屏2026-11-29 21 48 18" src="https://github.com/user-attachments/assets/1bfe9376-c34d-4e05-b05f-711e698e776c" />



这是一套 **Unity 手动挡汽车模拟/教学** 的项目，主要用来模拟手动挡车辆的起步、换挡、刹车、方向盘等操作，并带有中文教学提示。

### 1. `Control.cs`（核心控制脚本）
这是整个系统的主控制器，负责：

- **踏板与挡位**
  - 油门（W 键 / 按钮）
  - 脚刹（S 键 / 按钮）
  - 手刹
  - 离合踏板（Slider）
  - 挡位（0=空挡，1~6档，7=倒挡）

- **发动机与仪表**
  - 启动发动机（需要同时踩死离合 + 脚刹）
  - 转速（RPM）和速度计算
  - 半联动检测（离合在 0.6~0.8 区间时显示提示）

- **教学提示**（中文）
  - “请启动发动机”
  - “请把刹车踏板和离合踏板踩到底”
  - “请关闭手刹”
  - “请将离合器抬到半联动点”
  - “请起步” 等

- **转向灯**
  - 左右转向灯开关，并带闪烁效果和声音

- **音效**
  - 启动声、手刹声、转向灯声、换挡声

速度计算公式大致是根据转速和齿轮比推算的：
```csharp
velocity = (rpm * 1.985f * 60) / (gearRatio * 3.9f * 1000);
```

### 2. `HoldBreak.cs`
一个简单的**按住式按钮**脚本，用来实现脚刹的“按住持续刹车”效果。  
通过实现 `IPointerDownHandler` 和 `IPointerUpHandler`，在按下时调用 `control.footBrakeOn()`，松开时调用 `control.footBrakeOff()`。

### 3. `SteeringWheelUI.cs`
**方向盘 UI 控制**脚本，支持两种操作方式：

- 鼠标/手指拖动方向盘
- 键盘 A/D（或左右方向键）转向

特点：
- 最大转向角度可配置（默认 360°）
- 松手后自动回正
- 输出 `HorizontalInput`（-1 ~ 1），可直接传给车辆物理控制

---

### 总结
这是一套**手动挡汽车起步教学模拟器**的代码，重点在于：

## 扩展开发
你可以fork这个项目继续开发出更多的功能
1. 强制玩家按正确步骤操作（踩离合、踩刹车、挂挡、松手刹、半联动起步）
2. 用中文提示引导操作
3. 模拟转速、速度、挡位、转向灯等基本仪表和操作

整体风格比较像驾校模拟器或手游里的手动挡教学关卡。
