using System;

namespace LoanHotline
{
    public class ModEntry : IMod
    {
        public const long HOTLINE_NUMBER = 8888L;

        private ModLog log;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            log.Log("贷款热线初始化完成。");
        }

        public void OnEnable()
        {
            ModHook.OnNewGameStarted += OnNewGameStarted;
            ModHook.OnGameLoadedNormal += OnGameLoaded;
            ModHook.OnGoingSleepEarly += OnGoingSleep;
            ModHook.OnWakingUpLate += OnWakingUp;

            log.Log("贷款热线已启用：拨 8888 即可借款。");
        }

        public void OnDisable()
        {
            ModHook.OnNewGameStarted -= OnNewGameStarted;
            ModHook.OnGameLoadedNormal -= OnGameLoaded;
            ModHook.OnGoingSleepEarly -= OnGoingSleep;
            ModHook.OnWakingUpLate -= OnWakingUp;

            RemoveHotline();
            log.Log("贷款热线已停用。");
        }

        private void OnNewGameStarted(string scenarioId)
        {
            EnsureHotline();
        }

        private void OnGameLoaded()
        {
            EnsureHotline();
        }

        private void OnWakingUp()
        {
            EnsureHotline();
        }

        private void OnGoingSleep()
        {
            RemoveHotline();
        }

        private void EnsureHotline()
        {
            if (PlayerStore.Instance == null || PlayerStore.Instance.PhoneClientDict == null)
                return;

            PlayerStore.Instance.PhoneClientDict[HOTLINE_NUMBER] = new StorePhoneClient
            {
                displayName = "贷款热线",
                locID = "hotline_8888",
                dialogFuncId = HotlineDialogue.DIALOG_FUNC_ID,
                phoneState = StorePhoneClient.PhoneState.Regular,
                phoneClientType = StorePhoneClient.PhoneClientType.None,
                cooldownDuration = 0,
                currentCooldown = 0,
                dialedBefore = false,
                amountSpent = 0,
                stockType = 0
            };

            log.Log("贷款热线 8888 已注册。");
        }

        private void RemoveHotline()
        {
            if (PlayerStore.Instance == null || PlayerStore.Instance.PhoneClientDict == null)
                return;

            if (PlayerStore.Instance.PhoneClientDict.Remove(HOTLINE_NUMBER))
                log.Log("贷款热线 8888 已从电话簿移除。");
        }
    }
}
