# 贷款热线（Loan Hotline）

《Probably Stolen / 深空当铺》的一个自用降难度模组。

在游戏内的电话上拨打 **8888**，对面会问“你要借多少呢？”，提供三个选项：

- 1000
- 2000
- 5000

选择金额后，信用点立即到账；对方接着说“已汇入您的账户，祝您生活愉快。”，台词播完后自动挂断。**不用偿还，不限次数**；接通后直接按“结束”就是取消。

## 兼容性

- 当前针对游戏 **0.46D** 构建和测试。
- 1.0.x / 100-Rev14+ 的 `Dialogue` API 与 0.46D 不同，未测试；请以实际游戏版本为准。

## 构建

需要 [.NET SDK](https://dotnet.microsoft.com/download)（6.0 或更高，本项目用 `netstandard2.1`）。

```bash
dotnet build -c Release
```

默认游戏目录是：

```text
F:\SteamLibrary\steamapps\common\Probably Stolen
```

如果游戏不在这个位置，构建时覆盖 `GameDir`：

```bash
dotnet build -c Release /p:GameDir="D:\SteamLibrary\steamapps\common\Probably Stolen"
```

构建完成后，`LoanHotline.dll`、`manifest.xml` 和 `Localization/` 会自动复制到：

```text
<GameDir>\Mods\LoanHotline\
```

## 安装

1. 关闭游戏。
2. 确认 `<游戏目录>\Mods\LoanHotline\` 中包含：
   - `LoanHotline.dll`
   - `manifest.xml`
   - `Localization/zh.csv`、`Localization/en.csv`
3. 启动游戏，在“模组”菜单中启用 **贷款热线**，然后重启游戏。
4. 载入存档，用店内电话拨 **8888**。

开发时可在游戏根目录放一个空的 `dev.txt`，启用 F8 控制台和 F9 开发菜单；发布或正常游玩时不需要它。

## 实现说明

- 把 8888 注册进 `PlayerStore.Instance.PhoneClientDict`，使用普通的 `StorePhoneClient`。
- 用 Harmony Prefix 接管 `StorePhoneClient.GetCallDialog()`，仅当 `dialogFuncId == "loan_hotline"` 时返回自定义对话。
- 用另一个 Harmony Prefix 让 `GetLocalizedDisplayName()` 对这个联系人返回“贷款热线”，避免游戏自身本地化表报 `Translation Error`。
- 选择金额时通过 `ModHelper.AddCredit` 加钱，随后走游戏原生的电话对话结束流程挂断。
- 睡前会从 `PhoneClientDict` 移除 8888，醒来/读档时重新注册，避免把联系人写进存档。
- 不需要 `files`、`network` 等能力，`manifest.xml` 中的 `<Capabilities />` 为空。

## 卸载

删除 `<游戏目录>\Mods\LoanHotline\`，在模组菜单中禁用并重启即可。模组没有自定义存档数据；已经借到的信用点会留在存档里。
