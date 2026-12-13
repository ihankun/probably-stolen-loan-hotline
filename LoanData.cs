using System;

namespace LoanHotline
{
    public static class LoanData
    {
        public const string ModId = "loan_hotline";

        private const string ActiveKey = "loan_active";
        private const string BaseKey = "loan_base";
        private const string RateKey = "loan_rate";
        private const string TotalKey = "loan_total";
        private const string DueDayKey = "loan_due_day";

        public static bool IsActive
        {
            get { return ModHelper.GetModDataBool(ModId, ActiveKey) && Total > 0; }
        }

        public static int Base
        {
            get { return ModHelper.GetModDataInt(ModId, BaseKey, 0); }
        }

        public static int RatePercent
        {
            get { return ModHelper.GetModDataInt(ModId, RateKey, 0); }
        }

        public static int Total
        {
            get { return ModHelper.GetModDataInt(ModId, TotalKey, 0); }
        }

        public static int DueDay
        {
            get { return ModHelper.GetModDataInt(ModId, DueDayKey, 0); }
        }

        public static int DaysUntilDue
        {
            get { return Math.Max(0, DueDay - CurrentDay); }
        }

        public static int Interest
        {
            get { return Math.Max(0, Total - Base); }
        }

        private static int CurrentDay
        {
            get { return StoreStation.Instance != null ? StoreStation.Instance.dayCounter : 0; }
        }

        public static bool Start(int amount)
        {
            if (IsActive)
                return false;

            const int initialRate = 1;
            int total = CalculateTotal(amount, initialRate);

            ModHelper.SetModDataBool(ModId, ActiveKey, true);
            ModHelper.SetModDataInt(ModId, BaseKey, amount);
            ModHelper.SetModDataInt(ModId, RateKey, initialRate);
            ModHelper.SetModDataInt(ModId, TotalKey, total);
            ModHelper.SetModDataInt(ModId, DueDayKey, CurrentDay + 7);
            return true;
        }

        public static bool Defer()
        {
            if (!IsActive)
                return false;

            int newBase = Total;
            int newRate = RatePercent + 1;
            int newTotal = CalculateTotal(newBase, newRate);

            ModHelper.SetModDataInt(ModId, BaseKey, newBase);
            ModHelper.SetModDataInt(ModId, RateKey, newRate);
            ModHelper.SetModDataInt(ModId, TotalKey, newTotal);
            ModHelper.SetModDataInt(ModId, DueDayKey, CurrentDay + 7);
            return true;
        }

        public static void Clear()
        {
            ModHelper.RemoveModData(ModId, ActiveKey);
            ModHelper.RemoveModData(ModId, BaseKey);
            ModHelper.RemoveModData(ModId, RateKey);
            ModHelper.RemoveModData(ModId, TotalKey);
            ModHelper.RemoveModData(ModId, DueDayKey);
        }

        public static int CalculateTotal(int baseAmount, int ratePercent)
        {
            int daily = CalculateDailyInterest(baseAmount, ratePercent);
            return baseAmount + daily * 7;
        }

        public static int CalculateDailyInterest(int baseAmount, int ratePercent)
        {
            return (int)Math.Round(baseAmount * ratePercent / 100.0, MidpointRounding.AwayFromZero);
        }
    }
}
