using JollyCoop.JollyMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ColorConfig.Hooks.External
{
    public static class LukkyRGBModHooks
    {
        public static void ApplyLukkyModHooks()
        {
            ColorConfigMod.DebugLog("Initialising Lukky RGB Slider Hooks");
            try
            {
                typeof(LukkyMod.Main).GetMethod("ColorSlider_RGB2HSL", BindingFlags.Instance | BindingFlags.NonPublic).HookMethod(delegate (Action<LukkyMod.Main, On.JollyCoop.JollyMenu.ColorChangeDialog.ColorSlider.orig_RGB2HSL,
             ColorChangeDialog.ColorSlider> orig, LukkyMod.Main main, On.JollyCoop.JollyMenu.ColorChangeDialog.ColorSlider.orig_RGB2HSL origCode,
             ColorChangeDialog.ColorSlider colSlider)
                {
                    origCode(colSlider);
                });
                typeof(LukkyMod.Main).GetMethod("ColorSlider_HSL2RGB", BindingFlags.Instance | BindingFlags.NonPublic).HookMethod(delegate (Action<LukkyMod.Main, On.JollyCoop.JollyMenu.ColorChangeDialog.ColorSlider.orig_HSL2RGB,
                   ColorChangeDialog.ColorSlider> orig, LukkyMod.Main main, On.JollyCoop.JollyMenu.ColorChangeDialog.ColorSlider.orig_HSL2RGB origCode,
                   ColorChangeDialog.ColorSlider colSlider)
                {
                    origCode(colSlider);
                });
                ColorConfigMod.DebugLog("Sucessfully Initialised Lukky RGB Slider Hooks");
            }
            catch (Exception ex)
            {
                ColorConfigMod.DebugException("Unable to load hooks on to lukky RGB Sliders, either renamed or non-existant", ex);
            }

        }
    }
}
