using System;

namespace LoanHotline
{
    public static class HotlineDialogue
    {
        public const string DIALOG_FUNC_ID = "loan_hotline";

        public static Dialogue Create()
        {
            Dialogue dialogue = new Dialogue();
            dialogue.SetText("贷款热线", "你要借多少呢？");

            AddChoice(dialogue, 1000);
            AddChoice(dialogue, 2000);
            AddChoice(dialogue, 5000);

            return dialogue;
        }

        private static void AddChoice(Dialogue dialogue, int amount)
        {
            string label = amount.ToString();

            // The phone UI takes each choice bubble's text from the next
            // dialogue's plainText, and AddChoice ignores the choice entirely
            // when its item is null. Mirror the vanilla phone dialogues.
            Dialogue choiceLine = new Dialogue();
            choiceLine.SetText("PLAYER", label);

            Dialogue confirmation = new Dialogue();
            confirmation.SetText("贷款热线", "已汇入您的账户，祝您生活愉快。");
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
                () => Lend(amount),
                null);
        }

        private static void Lend(int amount)
        {
            ModHelper.AddCredit(amount, false);
        }
    }
}
