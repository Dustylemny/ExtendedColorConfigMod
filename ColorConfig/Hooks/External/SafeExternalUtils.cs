using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColorConfig.Hooks.External
{
    public static class SafeExternalUtils
    {
        public static void TryApplyBingoColors(Menu.Menu menu, string message)
        {
            if (ColorConfigMod.IsBingoOn)
                if (message == "STARTBINGO" || message == "LOADBINGO")
                    menu.TrySetExpeditionColorsToCustomColors(SmallUtils.ExpeditionSlugcat());
        }

        public static bool IsRainMeadowExpeditionMenu(Menu.Menu? expeditionMenu)
        {
            if (!ColorConfigMod.IsRainMeadowOn || expeditionMenu == null) return false;
            return expeditionMenu.GetType().FullName == "RainMeadow.ExpeditionOnlineMenu";
        }
    }
}
