using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Menu;
using JollyCoop.JollyMenu;
using RainMeadow;
using ColorConfig.WeakUITable;
using UnityEngine;
using ColorConfig.Hooks.External;

namespace ColorConfig.Hooks
{
    public static partial class ColorConfigHooks
    {
        public static void ExternalModHooks()
        {
            if (ColorConfigMod.IsLukkyRGBColorSliderModOn) 
                LukkyRGBModHooks.ApplyLukkyModHooks();
            if (ColorConfigMod.IsRainMeadowOn)
                RainMeadowHooks.ApplyRainMeadowHooks();
        }

        public static class RainMeadowUtils
        {
            public static void IsRainMeadowExpedition(Menu.Menu menu, string message)
            {
                if (message == "STARTARENA" || message == "LOADARENA")
                    menu.TrySetExpeditionColorsToCustomColors(SmallUtils.ExpeditionSlugcat());
            }
        }
    }
}
