# 小猫指针 · Cat Cursor Styles

给 Windows 10 / 11 上的 [Cat Cursor](https://github.com/brocketdesign/cat-cursor) 换一只猫。移动鼠标时它会转身追赶，拖选时伸爪按住小圆点，滚动滚轮时蜷成一团打滚。

**[下载 Windows 免安装版 v1.0.0](https://github.com/Hint-Leix/CatCursor-Styles/releases/download/v1.0.0/CatCursor-Styles-v1.0.0-Windows.zip)**　·　[发布说明](https://github.com/Hint-Leix/CatCursor-Styles/releases/tag/v1.0.0)

免安装版已包含原版 Cat Cursor v1.4。右键 ZIP 选择「全部解压」，打开文件夹后双击「启动黑猫（视频效果）.cmd」或「启动小猫.cmd」。

![午夜追赶和拍爪，以及乌梅、杏仁与云团的动作预览](preview.gif)

[午夜黑猫 · 17 秒](午夜黑猫预览.mp4) · [三款猫咪 · 17 秒](小猫动作预览.mp4) · [换装与使用说明](使用说明.txt) · [跟随测试与复现步骤](实验/动作与跟随.txt)

## 选择启动入口

如果已下载上面的免安装版，可以直接启动。若从 **Code → Download ZIP** 下载了源码，请先解压，再打开 [Cat Cursor v1.4 的发布页](https://github.com/brocketdesign/cat-cursor/releases/tag/v1.4)，下载 `Cat-Cursor-Windows.zip`。解压后将 `Cat Cursor.exe` 放到本项目的 `App` 文件夹里。

两个入口分别保存设置。若已有 Cat Cursor 在运行，先从托盘退出，再切换入口。

| 启动文件 | 初始样式 | 大小 | 待机 |
| --- | --- | ---: | --- |
| [启动黑猫（视频效果）.cmd](启动黑猫（视频效果）.cmd) | 午夜，黑毛金眼 | 100 | 约 6 秒坐下，约 40 秒打盹 |
| [启动小猫.cmd](启动小猫.cmd) | 我的燕尾服，绿眼红项圈 | 约 41 | 随机玩具 |

两个入口均默认静音，普通箭头会临时变为白边小圆点。想保留箭头，打开「光标」并取消「隐藏系统鼠标箭头」。按 **Ctrl + Alt + Shift + C** 暂停或恢复。从系统托盘退出后恢复普通箭头。

## 挑一只猫

在「样式」中往右滚动可以找到自定义猫咪。乌梅有红领结和金眼睛，杏仁有白手套和绿项圈，云团有蓝眼睛和蓬松尾巴。第二个入口还包括「之之」和两个可分别编辑的「我的燕尾服」副本。

选中一只猫后可以调整毛色、花纹、眼睛、体型和配饰。用猫模型编辑可以保留拍爪和摇尾巴。导入一张透明 PNG 后，图片整体会弹跳或旋转，图里的四肢不会独立活动。

- [Midnight](Midnight) 与 [Profile](Profile) 各自保存一套设置和样式。更新前先退出程序，备份这两个目录和自己导入的图片。
- [实验](实验) 中的 C# 示例可以离屏渲染预览，也可以复现跟随算法对比。预览通过模拟鼠标轨迹生成，省略了部分静置时间。
- 原版 Windows 程序由 [brocketdesign/cat-cursor](https://github.com/brocketdesign/cat-cursor) 提供。跟随对比参考 [miniongk/PawCursor](https://github.com/miniongk/PawCursor)。源代码目录不包含可执行文件。Release 中的 Windows 免安装包附带未经修改的 Cat Cursor v1.4，原版程序的权利归原作者所有。

## 版本校验

启动脚本仅匹配 v1.4 的 Windows 程序，校验失败会停止。上游程序未签名，使用前请核对来源。运行脚本时加上 `--check` 可单独检查文件，无需启动小猫。

| 文件 | SHA-256 |
| --- | --- |
| Cat-Cursor-Windows.zip | `65ce3fe78d28ac12f3b616cf98a1d5a1832522f6da76174fbc690e71a7e24362` |
| Cat Cursor.exe | `7b870cee26a433bf1e055633b6c237249a395502abb71e8f673ddaa9de70cd50` |
