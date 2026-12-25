### GitHub 連結: https://github.com/cobrayen-lab/1151VR-HW8-414262026-YCT
### YouTube 連結: https://youtu.be/UfcRotBWB7c
### 製作流程:

1. **建立 2D 遊戲場景**
   - 在 Unity 建立 `MiniGame` 場景，放入貓咪、紅旗、雲朵和天空背景。
   <img width="120" height="95" alt="螢幕擷取畫面 2026-12-25 140159" src="https://github.com/user-attachments/assets/73452069-44a8-4139-b8b5-5466f0f8ff15" /><img width="83" height="83" alt="螢幕擷取畫面 2026-12-25 140244" src="https://github.com/user-attachments/assets/0f05dc25-0e45-420f-bbc1-7887285d4ab0" /><img width="266" height="130" alt="螢幕擷取畫面 2026-12-25 140212" src="https://github.com/user-attachments/assets/596c0953-9f78-479b-b522-d699012eb112" /><img width="512" height="512" alt="Cloudy_Sky-Blue_03-1024x512" src="https://github.com/user-attachments/assets/9f9942a3-76cc-43ca-8b0b-b906de157d94" />
   - 將六個雲台左右交錯排列，形成一條往上跳的路線。
   - 放大貓咪、縮小雲台和旗子，背景使用原本提供的天空圖片。

2. **設定玩家的 Physics 元件**
   - 為貓咪加入 `Rigidbody2D` 和 `Circle Collider 2D`。
   - 將 `Gravity Scale` 設為 `3`，讓角色下落時更有重量感。
   - 凍結 Z 軸旋轉，避免貓咪碰到平台時翻倒。

3. **製作 `PlayerController.cs`**
   - 使用左右方向鍵控制角色的水平移動。
   - 依移動方向將 `localScale.x` 設為 `1` 或 `-1`，讓貓咪轉向。
   - 判斷玩家是否站在平台上，按下 `Space` 時使用 `AddForce` 施加向上的瞬間推力。

4. **設定雲朵平台**
   - 為每個雲台加入 `Box Collider 2D` 和靜態 `Rigidbody2D`。
   - 使用 `Platform Effector 2D` 設定單向碰撞，讓玩家能從下方跳穿雲台，並在下落時站到平台上。
   - 調整雲台的碰撞範圍和左右間距，讓玩家能逐層跳到終點。

5. **建立貓咪走路動畫**
   - 從貓咪素材圖切出 `cat_walk1`、`cat_walk2` 和 `cat_walk3`，製作循環播放的 `Walk` Animation Clip。
   - 建立 `Cat` Animator Controller，加入 `Idle` 和 `Walk` 兩個狀態。
   - 使用 `Walking` 參數切換動畫。角色在平台上移動時播放 `Walk`，停下時回到 `Idle`。

6. **設定相機跟隨**
   - 在主相機加入 `CameraFollow.cs`，並指定玩家物件。
   - 相機直接跟隨玩家的 Y 座標，保留固定的垂直偏移，讓畫面跟著玩家上升。

7. **製作終點與通關畫面**
   - 將紅旗放在最後一個雲台，為紅旗加入 `Box Collider 2D` 並勾選 `Is Trigger`。
   - 在 `PlayerController.cs` 使用 `OnTriggerEnter2D` 偵測玩家碰到紅旗，接著載入 `ClearScene`。
   - 在 `ClearScene` 的 Canvas 顯示 **Win**，並加入 **Try Again** 按鈕。點擊按鈕即可回到 `MiniGame`。
   - 將 `MiniGame` 和 `ClearScene` 加入建置清單，並在 Unity Play 模式測試遊戲流程。

### 相關操作

| 按鍵或操作 | 功能 |
| --- | --- |
| `←` | 向左移動，貓咪面向左方 |
| `→` | 向右移動，貓咪面向右方 |
| `Space` | 站在平台上時向上跳躍 |
| 點擊 **Try Again** | 回到起點並重新遊玩 |

#### 遊戲操作流程

1. 在 Unity 開啟 `MiniGame.unity`，按下 **Play**。
2. 使用方向鍵移動貓咪，搭配空白鍵從起始雲台往上跳。
3. 逐層跳上雲台，相機會跟著貓咪的高度移動。
4. 碰到最後一個雲台上的紅旗，自動進入顯示 **Win** 的通關畫面。
5. 按下 **Try Again**，回到遊戲起點。

### 開發過程遇到的問題與解決方式

| 問題 | 解決方式 |
| --- | --- |
| 原本的雲台和旗子偏大，貓咪在畫面中不明顯 | 縮小雲台和紅旗、放大貓咪，並將雲台改成簡單的白色像素雲。 |
| 縮小雲台後，玩家的落腳空間變少 | 縮短左右雲台的間距，配合圖案大小調整碰撞範圍，再逐層測試跳躍路線。 |
| 雲台需要讓玩家從下方穿過，也要能在上方站立 | 使用 `Platform Effector 2D` 設定單向碰撞。 |
| 紅旗圖案的大小和觸發範圍有落差 | 調整旗子圖片的 `Pixels Per Unit`，讓旗子圖案和 Trigger 範圍對齊。 |
