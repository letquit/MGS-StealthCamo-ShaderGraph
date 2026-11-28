# MGS 隐形迷彩演示

在 Unity 打开 `Assets/Scenes/SampleScene.unity` 并进入 Play Mode。点击 Game 视图以接收输入。

| 操作 | 效果 |
| --- | --- |
| `WASD` / `Space` | 保持原有的移动与跳跃 |
| `C` | 装备或卸下迷彩；装备时替换 Player 模型各材质槽并关闭其投影，卸下时恢复 |
| 装备后按住 `Tab` | 显示道具说明；松开后隐藏 |
| 鼠标左键 | 手动触发士兵指认和头顶红色感叹号；再次点击会重新计时 |

开场默认未装备。观察正前方货箱的条纹穿过角色轮廓，可比较开启前后的折射。迷彩继续使用 `Assets/Shaders/StealthCamo.shadergraph` 和原有材质，演示场景的 Player 摄像机强制启用 Opaque Texture。血条是静态展示，士兵反应不含自动侦测、巡逻或战斗系统。

运行回归测试：在 Unity Test Runner 的 **PlayMode** 页运行 `StealthDemoTests`。测试覆盖迷彩、材质和投影恢复、道具图标与说明、士兵动画、感叹号和重复触发。

界面和士兵演示素材取自 Daniel Ilett 的示例项目。随附许可见 `Assets/StealthDemo/Tutorial-LICENSE.txt`。
