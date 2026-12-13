using System;

namespace LoanHotline
{
    public static class LoanCollector
    {
        public const string Identifier = "loan_hotline_collect";

        public static StoreClient Create()
        {
            int total = LoanData.Total;
            int baseAmount = LoanData.Base;
            int interest = LoanData.Interest;

            StoreClient client = new StoreClient();
            client.identifier = Identifier;
            client.displayName = LocHelper.GetLocalizedClientName("name_loan_shark");
            client.spriteName = SpriteDict.GetLoanSharkSpriteName();
            StoreClientFactionSetup.InitBlackMarket(client);
            client.dismissable = false;
            client.clientIntent = StoreClient.ClientIntent.DIALOGUE;

            Dialogue payLine = new Dialogue();
            payLine.SetText("PLAYER", "立即归还");

            Dialogue deferLine = new Dialogue();
            deferLine.SetText("PLAYER", "下次归还");

            Dialogue lastLine = new Dialogue();
            lastLine.SetText(client.displayName, $"当前应还 {total} 信用点（欠款 {baseAmount} + 本期利息 {interest}）。");

            client.mainDialogue
                .SetText(client.displayName, "时间到了。你借的钱该还了。")
                .SetNextDialogue(lastLine);

            lastLine.SetStartAction(() =>
            {
                if (lastLine.choices.Count > 0)
                    return;

                lastLine.AddChoice(
                    DirectoryMaster.Item("$"),
                    "立即归还",
                    "",
                    payLine,
                    () => Pay(client, payLine, total),
                    () => PlayerStore.Instance != null && PlayerStore.Instance.playerCash >= total);

                lastLine.AddChoice(
                    DirectoryMaster.Item("$"),
                    "下次归还",
                    "",
                    deferLine,
                    () => Defer(client, deferLine),
                    null);
            });

            client.AddBasicDialog();
            client.CompleteClientCreation();
            return client;
        }

        private static void Pay(StoreClient client, Dialogue payLine, int total)
        {
            if (PlayerStore.Instance == null || PlayerStore.Instance.playerCash < total)
            {
                payLine.NextDialogue()
                    .SetText(client.displayName, "你的钱不够。下次我再来。")
                    .SetEndAction(() => DialogUIManager.Instance.CurrentClientLeave());
                return;
            }

            ModHelper.AddCredit(-total, false);
            LoanData.Clear();

            payLine.NextDialogue()
                .SetText(client.displayName, "钱货两清。别再让我跑一趟。")
                .SetEndAction(() => DialogUIManager.Instance.CurrentClientLeave());
        }

        private static void Defer(StoreClient client, Dialogue deferLine)
        {
            if (!LoanData.Defer())
            {
                deferLine.NextDialogue()
                    .SetText(client.displayName, "这笔账已经结清了。")
                    .SetEndAction(() => DialogUIManager.Instance.CurrentClientLeave());
                return;
            }

            int newTotal = LoanData.Total;
            int newRate = LoanData.RatePercent;

            deferLine.NextDialogue()
                .SetText(client.displayName, $"下周这个时候我还会来。届时应还 {newTotal} 信用点（日息 {newRate}%）。")
                .SetEndAction(() => DialogUIManager.Instance.CurrentClientLeave());
        }
    }
}
