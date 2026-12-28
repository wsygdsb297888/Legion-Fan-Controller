# 联想拯救者 5/6 代风扇控制器（Lenovo Legion 5/6 Fan Controller）

![稳定版](https://img.shields.io/github/v/release/Kangarroar/Legion-5-6-Fan-Controller?style=flat-square\&label=Stable)
![预发布版](https://img.shields.io/github/v/release/Kangarroar/Legion-5-6-Fan-Controller?include_prereleases\&style=flat-square\&label=Pre-release)
![许可证](https://img.shields.io/github/license/Kangarroar/Legion-5-6-Fan-Controller?style=flat-square)
![问题反馈](https://img.shields.io/github/issues/Kangarroar/Legion-5-6-Fan-Controller?style=flat-square)
![下载量](https://img.shields.io/github/downloads/Kangarroar/Legion-5-6-Fan-Controller/total?style=flat-square)

一款适用于 **联想拯救者（Legion 5/6 代）** 笔记本的 Windows 风扇控制工具。
基于 [Kangarroar/Legion-Fan-Controller](https://github.com/Kangarroar/Legion-Fan-Controller) 分支开发，其上游为 [LegionGen5-6FanControl_WinRing_Smokeless_I-OPortsMethod](https://github.com/Z4ndyz/LegionGen5-6FanControl_WinRing_Smokeless_I-OPortsMethod)。

> **非官方简体中文版声明**
>
> 本仓库是基于 [Kangarroar/Legion-Fan-Controller](https://github.com/Kangarroar/Legion-Fan-Controller) 的第三方简体中文汉化版本，**与原作者无关**，也不代表原作者立场。
> 原项目及其中依赖的驱动、二进制文件版权归各自作者所有；本仓库仅对界面、弹窗提示与说明文档做简体中文翻译，并沿用原项目的 **GNU GPLv3** 许可证（见 [LICENSE.md](LICENSE.md)）。
> 本工具涉及风扇 EC 硬件控制，仅适用于联想拯救者 5/6 代机型，使用风险请自行承担；原版功能问题请前往原项目仓库反馈。

<img width="986" height="793" alt="image" src="https://github.com/user-attachments/assets/ea1b5436-1a6c-46d9-ad5c-b43c1c08d1b3" />

---

## 运行要求

* Windows 10/11（64 位）
* 联想拯救者 5/6 代系列笔记本
* 管理员权限
* .NET 6.0 Desktop Runtime
* PawnIO

---

## 安装与使用

1. 从 [Releases 页面](https://github.com/Kangarroar/Legion-5-6-Fan-Controller/releases) 下载最新版本
2. 解压 ZIP 文件
3. 右键 `LenovoFanController.exe` → **以管理员身份运行**
4. 按界面提示完成 PawnIO 的安装步骤

更多信息可查看 [Wiki](https://github.com/Kangarroar/Legion-Fan-Controller/wiki)。
> 使用风险请自行承担。

---

## 中文化说明

当前中文分支主要修改：

* `Lenovo Fan Controller/MainWindow.xaml`：主界面标题、模式按钮、监控卡片、风扇曲线编辑器、高级设置、加载/保存配置及托盘菜单
* `Lenovo Fan Controller/MainWindow.xaml.cs`：设置对话框、PawnIO 安装引导、首次运行提示、错误与确认弹窗、曲线编辑节点弹窗
* `Lenovo Fan Controller/FirstRunHelper.cs`：首次运行安全警告
* `Lenovo Fan Controller/Hardware/PawnIOInstaller.cs`：PawnIO 安装进度提示
* `Lenovo Fan Controller/Package.appxmanifest`：应用显示名称与描述
* `FanControl/FanControl/Window1.xaml`：旧版界面中的可见标签

内部配置键名、注册表键名、模式标识（`balanced` / `performance` / `quiet`）以及配置文件路径保持原样，避免破坏已有配置兼容性。

---

## 原版 README — LegionGen5-6FanControl_WinRing_Smokeless_I-OPortsMethod

```
联想拯救者 5/6 代风扇控制方法

请务必以管理员身份运行程序（.exe），否则无法工作。
请确保系统中的 WinRing0x64.sys 没有被阻止使用，否则程序无法工作。

构建解决方案后，将 fan_config.txt 中的数值文件放在 .exe 附近使用。

这个项目是我利用空闲时间完成的，目的是摆脱 RwDrv.sys，改用更不容易触发
IRQL 错误和蓝屏（BSOD）的驱动。
在此之前，我使用的是 LFC（Rodpad 开发的 Legion Fan Control），之后改用脚本
控制风扇，不过脚本仍然使用 RwDrv.sys，只是方式更安全一些。
非常感谢 SmokelessCPU 允许我分享这些文件，并提供了通过 WinRing0x64.sys 和
I/O 端口读写 EC 的方法。
https://github.com/SmokelessCPUv2
非常感谢 Discord 上的 @akillisandalye 帮助我完成 EC 映射。

免责声明：由于我并没有 Legion 5 代机型，可能无法修复相关问题，目前也没有
精力处理；其他人可以接手这份代码并完成修复。
在我自己的 Legion 6 代 Legion 5 Pro 上测试可以完美运行。

风扇曲线每 15 秒检查一次，并按需自动调整；如果你自行编译源码，可以在 main
函数中把定时器改小。

你可以按 Fn+Q 模式分别设置风扇曲线：
安静模式（1）、默认模式（2），性能和自定义模式（3/255）共用同一条风扇曲线。
我原本可以把它们分开，但考虑到拯救者笔记本本身的逻辑也是如此，所以保持同一条曲线。

修改 fan_config.txt 文件中的 legion_gen 数值，以对应你的拯救者代数：
5 或 6。

风扇 RPM 最小可以设为 0。建议不要超过 5000，联想默认曲线最高为 4400，
而狂暴模式的转速通常在 5000 左右；即使设置得更高，风扇也只会以能达到的最高转速运转。

我提供的配置文件里其余数值对应我的风扇曲线：

        # 节点数量：9
        # 加速/减速值：2
        # CPU 升温曲线温度节点   11 45 55 60 65 70 75 80 90
        # CPU 降温曲线温度节点   10 43 53 58 63 68 73 78 87
        # GPU 升温曲线温度节点   11 50 55 60 63 66 69 72 75
        # GPU 降温曲线温度节点   10 48 53 58 61 63 67 70 73
        # 散热器升温曲线温度节点 11 50 55 65 70 75 80 85 90
        # 散热器降温曲线温度节点 10 48 53 63 68 73 78 83 85
        # 安静模式 RPM          0 0 0    1800 2500 3200 3500 3800 4400
        # 默认模式 RPM          0 0 2200 3200 3500 3800 4100 4400 4700
        # 性能/自定义模式 RPM   0 0 2200 3600 3900 4200 4500 4800 5000

关于风扇配置文件的免责声明：

不要使用超过 9 个节点，否则这些设置会被忽略，并可能引发问题。我没有进行过
大量测试。使用少于 9 个节点应该没问题，因为我做了一些填充和检查，看起来
是正常的，但我没有时间和精力做完整验证。

关于风扇配置文件的第二条免责声明：

如果 RPM 数值不是递增顺序，或者升温/降温温度节点不是递增顺序，风扇曲线就
无法正常工作。请确保 RPM 数值以及升温和降温数值都按递增顺序排列。另外，
请确保每一对升温值对应的降温值都比它小。希望我提供的配置文件能作为清晰示例。

仓库中已经提供了一些编译好的二进制文件，但最好还是自己编译，因为 Windows
可能会将它们标记为风险文件。
你可以在 `FanControl/FanControl/bin/Debug/net8.0` 找到它们。

应用使用 net8.0 构建。
运行应用所需文件如下：

runtimes
fan_config_balanced.txt
fan_config_perfcust.txt
fan_config_quiet.txt
FanControl.deps.json
FanControl.dll
FanControl.exe
FanControl.pdb
FanControl.runtimeconfig.json
System.CodeDom.dll
System.Management.dll
WinRing0x64.dll
WinRing0x64.dll
WinRing0x64.dll
WinRing0x64.sys

# 额外提供了一个调试版 .exe 压缩包，它仍然会应用风扇曲线，但也会显示曲线数值。
如果你使用了少于 9 个风扇曲线节点，却看到 10（整数）和 0xA 个节点，不用担心，
因为我填充到了这个长度；你的曲线本身不会改变，只要记住不要使用超过 9 个节点。
#

欢迎随意 Fork 和修改，只要保留 LICENSE.md 即可。

### 我目前不打算做图形界面，也没有这方面的经验，至少现在没有，以后可能也不会有，所以不用等。 ###