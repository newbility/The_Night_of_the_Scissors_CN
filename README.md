# 《剪刀之夜》简体中文汉化 v1.0.0

The Night of the Scissors · Windows Steam 版 · 非官方简体中文补丁

**[下载正式版 ZIP（27.0 MiB）](https://github.com/newbility/The_Night_of_the_Scissors_CN/releases/download/v1.0.0/Scissors-CN-v1.0.0.zip)** · [SHA-256 校验文件](https://github.com/newbility/The_Night_of_the_Scissors_CN/releases/download/v1.0.0/Scissors-CN-v1.0.0.zip.sha256) · [发布页](https://github.com/newbility/The_Night_of_the_Scissors_CN/releases/tag/v1.0.0)

请下载上面的安装包。GitHub 自动生成的 Source code 压缩包只包含仓库文件，安装器源码还需要本地生成的资源差分才能构建。

SHA-256 `f5683baebb8e9e232f63cd00806afd70d5985cbd43461f540df64a8e3663dbfc`

![剪刀之夜中文标题](screenshots/title.png)

## 游戏画面

![中文主菜单](screenshots/menu.png)

![凯文与亚当的开场对白](screenshots/intro3.png)

## 安装和恢复

1. 购买并安装 [Steam 版游戏](https://store.steampowered.com/app/1975180/)，完整解压汉化 ZIP。需要 Windows 和 .NET Framework 4.8。安装后净增约 62 MB（含备份），安装或恢复前建议预留 110 MB 可用空间。
2. 退出游戏，运行 `ScissorsCN.exe`，浏览或粘贴包含 `The Night of the Scissors.exe` 的游戏根目录。点击“检查状态”，确认后点“安装汉化”。
3. 从 Steam 启动，在 **Settings → Language** 用左右键选择 **简体中文**。安装器不会自动修改语言设置。固定标题、开场人名和已汉化的贴图在其他语言下也会显示中文。
4. **恢复或升级**前先在游戏中切回 English 并退出。用安装器“恢复原版”，检查恢复结果后再装新版本。已装预览版 1 或 2 的玩家也请先恢复。预览版 2 与本版的汉化内容相同。
5. 保留游戏目录内的 `.scissors-cn.bak` 备份和 `.scissors-cn.txt` 事务记录。出现冲突时请勿手动覆盖，在“检查状态”结果框内全选并复制兼容信息，附上版本和截图到 [Issues](https://github.com/newbility/The_Night_of_the_Scissors_CN/issues) 反馈。

## 汉化范围与兼容性

- 适配基准为 Windows Steam 1.3.1，App 1975180，Build 10410999。包含 142 条文本和已有字幕、标题及标志、亚当和凯文的开场人名，以及 9 张场景标牌和涂鸦。保留部分装饰性英文、品牌和署名。未处理语音。
- 安装器校验字体资源、四个场景、两份贴图数据及其索引，并核对 TextMesh Pro 组件。缺文件、差分源不符、输出校验失败或存在未知修改时停止。仅 TMP 版本未知且其余条件满足时可明确确认“尝试强制安装”。可能出现漏译、显示异常、启动失败或存档及平台问题。恢复仅覆盖补丁管理的文件，建议先备份个人数据。
- 预览版 2 的隔离副本实测覆盖主菜单、设置和开场对白。9 张贴图已核对载入及场景材质绑定，未逐处走到现场验证。安装、检查、恢复及预览版 1 升级流程已在副本验证，模拟文件冲突和未知组件仅用于检查保护机制。
- 正式版沿用上述汉化资源，更新安装器版本标识、旧版记录识别和说明，未重新运行游戏或安装器。未验证全剧情、全部分支、真实 Steam 启动、成就、存档双向读取、云同步和其他发行版本。

## 版权与免责声明

1. 本补丁仅供学习与交流使用，不得用于任何商业用途，请在已购买正版游戏的前提下使用。
2. 游戏文本及资源的版权归开发者/发行商所有；仅本项目原创中文译文采用 CC BY-NC-SA 4.0（署名－非商业性使用－相同方式共享 4.0 国际）；字体使用匯文明朝體 GBK 1.001，遵循随附 Font-License.txt 中的字体授权声明。如有侵权，请联系移除。
3. 本汉化包为非官方汉化程序，对于使用汉化包而造成的任何损失，本人不负任何责任。
4. 您肯定已经详细阅读并已理解本协议，并同意严格遵守免责声明的各条款和条件。如不同意，请勿使用。

原创中文译文署名 newbility，协议全文见 https://creativecommons.org/licenses/by-nc-sa/4.0/ 。该协议不覆盖原作、字体、程序或其他美术资源。
