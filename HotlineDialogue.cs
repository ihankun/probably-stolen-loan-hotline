using System;

namespace LoanHotline
{
    public static class HotlineDialogue
    {
        public const string DIALOG_FUNC_ID = "loan_hotline";

        public static Dialogue Create()
        {
            if (LoanData.IsActive)
                return CreateActiveLoanDialogue();

            return CreateNewLoanDialogue();
        }

        private static Dialogue CreateNewLoanDialogue()
        {
            Dialogue dialogue = new Dialogue();
            dialogue.SetText("贷款热线", "贷款热线。借款 7 天后归还，日息 1%。");

            Dialogue question = dialogue.NextDialogue();
            question.SetText("贷款热线", "你要借多少呢？");

            AddChoice(question, 1000);
            AddChoice(question, 2000);
            AddChoice(question, 5000);

            return dialogue;
        }

        private static Dialogue CreateActiveLoanDialogue()
        {
            int days = LoanData.DaysUntilDue;
            string text = days <= 0
                ? $"你还有未还清的贷款。当前应还 {LoanData.Total} 信用点，今天会有人上门收款。先还清再来借吧。"
                : $"你还有未还清的贷款。当前应还 {LoanData.Total} 信用点，{days} 天后到期。先还清再来借吧。";

            Dialogue dialogue = new Dialogue();
            dialogue.SetText("贷款热线", text);
            dialogue.SetEndAction(() =>
            {
                if (PhoneUIManager.Instance != null)
                    PhoneUIManager.Instance.OnPhoneDialogEnd();
            });
            return dialogue;
        }

        private static void AddChoice(Dialogue dialogue, int amount)
        {
            string label = amount.ToString();
            int total = LoanData.CalculateTotal(amount, 1);

            // The phone UI takes each choice bubble's text from the next
            // dialogue's plainText, and AddChoice ignores the choice entirely
            // when its item is null. Mirror the vanilla phone dialogues.
            Dialogue choiceLine = new Dialogue();
            choiceLine.SetText("PLAYER", label);

            Dialogue confirmation = new Dialogue();
            confirmation.SetText("贷款热线", $"已汇入您的账户。7 天后需归还 {total} 信用点，祝您生活愉快。");
            confirmation.SetEndAction(() =>
            {
                if (PhoneUIManager.Instance != null)
                    PhoneUIManager.Instance.OnPhoneDialogEnd();
            });
            choiceLine.SetNextDialogue(confirmation);

            dialogue.AddChoice(
                DirectoryMaster.Item("$"),
                label,
                "",
                choiceLine,
                () => Lend(amount, confirmation),
                null);
        }

        private static void Lend(int amount, Dialogue confirmation)
        {
            if (!LoanData.Start(amount))
            {
                confirmation.SetText("贷款热线", "你还有未还清的贷款，先还清再来借吧。");
                return;
            }

            ModHelper.AddCredit(amount, false);
        }
    }
}
