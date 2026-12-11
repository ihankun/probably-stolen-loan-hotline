using HarmonyLib;

namespace LoanHotline
{
    [HarmonyPatch(typeof(StorePhoneClient), nameof(StorePhoneClient.GetCallDialog))]
    internal static class PhoneClientPatch
    {
        private static bool Prefix(StorePhoneClient __instance, ref Dialogue __result)
        {
            if (__instance == null || __instance.dialogFuncId != HotlineDialogue.DIALOG_FUNC_ID)
                return true;

            __result = HotlineDialogue.Create();
            return false;
        }
    }

    [HarmonyPatch(typeof(StorePhoneClient), nameof(StorePhoneClient.GetLocalizedDisplayName))]
    internal static class PhoneNamePatch
    {
        private static bool Prefix(StorePhoneClient __instance, ref string __result)
        {
            if (__instance == null || __instance.dialogFuncId != HotlineDialogue.DIALOG_FUNC_ID)
                return true;

            __result = "贷款热线";
            return false;
        }
    }
}
