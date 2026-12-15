<p align="center"><img src="panel/icon.png" width="92" alt="夜场鸡尾酒图标"></p>
<h1 align="center">夜场 · NightShift</h1>
<p align="center">《酒鬼女神的酒诡》Windows 单机调节面板</p>

![玩家属性和快捷配置](panel/preview.png)

夜场用 WPF 显示实测值和目标值，通过 UE4SS Lua 模组与本地游戏交换数据。启动前可排队，进入牌桌后可继续调整。默认不勾选任何项目。

- **玩家与对手**　调整等级、金币、蜡烛、手牌、灵魂、醉酒度、上限和 TP。
- **酒诡卡**　十张卡各有四档按钮，也可一次选中全部四阶。改阶不会自动解锁卡牌。
- **预设与锁定**　保存一套本地预设，可叠加快捷配置。锁定按约 450 毫秒的间隔检查，不能保证抢在结算前生效。

![单卡分级选择](panel/cards.png)

## 运行

需要 Windows x64、.NET Framework 4.8 和 PowerShell 7。游戏和第三方联动组件不随仓库分发。将项目放到游戏文件夹旁边，保持以下结构。

```text
游戏所在目录/
├── PUKEY GODDESS SHOT TRICK/
│   └── PUKEY_GODDESS_SHOT_TRICK/Binaries/Win64/
└── NightShift-Panel/
    ├── panel/
    └── NightShift.exe    # 本地编译生成
```

在项目根目录打开 PowerShell 7，执行以下命令。

```powershell
.\panel\build.ps1
.\panel\Fetch-UE4SS.ps1
.\NightShift.exe
```

第二条命令从 [UE4SS 官方发行页](https://github.com/UE4SS-RE/RE-UE4SS/releases/tag/experimental-latest) 获取固定构建并核对 SHA-256。若上游已替换该实验构建，下载可能失败。请勿用未校验的同名文件代替。

首次使用请关闭游戏，勾选要调整的数值，点击“应用设置”或“应用并启动游戏”。联动需单独启用，会在游戏 Win64 目录安装 UE4SS 和本地模组。仅在信任本地游戏程序时启动。详情见[使用说明](面板使用说明.md)。

## 验证范围

此项目是非官方实验工具。仅支持 `panel/Link.cs` 中指定的游戏版本。已检查面板渲染、分级交互、组件启停、请求协议和模拟对象上的 24 个数值。**未经实际游戏对局验证。** 游戏可能自动保存进度，停用联动不会回退存档。建议先备份自己的存档。

```powershell
# 编译并准备 UE4SS 后进行离线测试，不启动游戏
.\NightShift.exe --test | Out-Null
Get-Content .\panel\check.txt
# 以下测试另需 Python 和 Lupa
python -m pip install lupa
python .\panel\test_bridge.py
```

## 工程结构

| 文件 | 用途 |
| --- | --- |
| `panel/Panel.cs` | 窗口、表格、分级按钮和预设 |
| `panel/Link.cs` | 版本核对、组件管理和本地文件通信 |
| `panel/main.lua` | 游戏内联动与回读 |
| `panel/NightShift.ico` | 16 至 256 像素的多尺寸程序图标 |
| `panel/build.ps1` | 调用本机 .NET Framework 编译器构建程序 |
