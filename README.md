# 贷款热线（Loan Hotline）

《Probably Stolen / 深空当铺》的一个自用贷款模组。

> ⚠️ 0.2.0 会修改现金和存档中的贷款数据。升级/测试前请先备份存档。

在游戏内的电话上拨打 **8888** 借款。借款后 **7 天**（D+7）贷款鲨会上门催收，需要归还本金和利息。

## 0.2.0 规则

- 首次借款可选 **1000 / 2000 / 5000** 信用点。
- 初始日息 **1%**（0.01）：借 1000，7 天后还 1070。
- 到期时催收员会给出两个选项：
  - **立即归还**：现金足够时扣款结清。
  - **下次归还**：利率 +1%，以当前欠款为新基数重新计算，再等 7 天。
- 逾期不还，每次“下次归还”利率都 +1%：
  - 1000 → 7 天后还 1070
  - 不还 → 基数 1070，日息 2% = 21（四舍五入），下次还 1217
  - 再不还 → 基数 1217，日息 3% = 37，下次还 1476
- **一次只能有一笔贷款**；有欠款时拨 8888 只会提示先还清，不再放新款。
- 现金不足时“立即归还”不可点，只能选“下次归还”，利率照涨。
- 催收员**不可跳过**，不对话不能结束当天。
- v0.1.0 的旧借款没有记录，不追讨；只追踪 v0.2.0 之后新借的贷款。

## 兼容性

- 当前针对游戏 **0.46D** 构建和测试。
- 1.0.x / 100-Rev14+ 的 `Dialogue` / `StoreClient` API 与 0.46D 不同，未测试；请以实际游戏版本为准。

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
- 贷款状态用 `ModHelper.SetModData* / GetModData*` 按存档保存：计息基数、日息百分比、应还总额、到期日。
- 到期日开卷帘门时，`ModHook.OnGenerateCustomerVeryLate` 会检查贷款；到期则把催收员插入顾客队列队首。
- 催收员复用游戏原版贷款鲨的立绘和名字：
  - `SpriteDict.GetLoanSharkSpriteName()`
  - `LocHelper.GetLocalizedClientName("name_loan_shark")`
  - `StoreClientFactionSetup.InitBlackMarket(...)`
  - `dismissable = false`，所以不对话不能结束当天。
- 选择“立即归还”时通过 `ModHelper.AddCredit(-总额)` 扣款；选择“下次归还”时更新利率、基数和到期日。
- 睡前会从 `PhoneClientDict` 移除 8888，醒来/读档时重新注册，避免把电话联系人写进存档；贷款数据则有意保留在存档中。
- 不需要 `files`、`network` 等能力，`manifest.xml` 中的 `<Capabilities />` 为空。

## 卸载

删除 `<游戏目录>\Mods\LoanHotline\`，在模组菜单中禁用并重启即可。

- 已经借到的信用点、已经支付的还款都会留在存档里。
- 如果卸载时还有未还清的贷款，贷款数据会留在存档中；重新启用模组后会继续追讨。永久删除模组则不会再有催收员上门。
