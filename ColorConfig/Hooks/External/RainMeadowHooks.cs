using ColorConfig.WeakUITable;
using RainMeadow;
using Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ColorConfig.Hooks.External
{
    public static class RainMeadowHooks
    {
        public static void ApplyRainMeadowHooks()
        {
            try
            {
                ApplyRainMeadowArenaConfigHooks();
                ColorConfigMod.DebugLog("Rain meadow hooks success!");
            }
            catch (Exception ex)
            {
                ColorConfigMod.DebugException("Error hooking to rain meadow", ex);
            }
        }
        public static void ApplyRainMeadowArenaConfigHooks()
        {
            try
            {
                typeof(ColorSlugcatDialog).GetMethod("AddColorButtons", BindingFlags.Instance | BindingFlags.Public).HookMethod(ColorSlugcatDialog_AddColorButtons);
                typeof(ColorSlugcatDialog).GetMethod("RemoveColorButtons", BindingFlags.Instance | BindingFlags.Public).HookMethod(ColorSlugcatDialog_RemoveColorButtons);
                typeof(ColorSlugcatDialog).GetMethod("AddColorInterface", BindingFlags.Instance | BindingFlags.Public).HookMethod(ColorSlugcatDialog_AddColorInterface);
                typeof(ColorSlugcatDialog).GetMethod("RemoveColorInterface", BindingFlags.Instance | BindingFlags.Public).HookMethod(ColorSlugcatDialog_RemoveColorInterface);
                typeof(ColorSlugcatDialog).GetMethod("Update", BindingFlags.Instance | BindingFlags.Public).HookMethod(ColorSlugcatDialog_Update);
                typeof(ColorSlugcatDialog).GetMethod("SliderSetValue", BindingFlags.Instance | BindingFlags.Public).HookMethod(ColorSlugcatDialog_SlidersSetValue);
                typeof(ColorSlugcatDialog).GetMethod("ValueOfSlider", BindingFlags.Instance | BindingFlags.Public).HookMethod(ColorSlugcatDialog_ValueOfSlider);
                ColorConfigMod.DebugLog("successfully applied arena color config hooks!");
            }
            catch (Exception ex)
            {
                ColorConfigMod.DebugException("Unable to load hooks on to rain meadow arena color config, either renamed or non-existant", ex);
            }
        }

        public static void ColorSlugcatDialog_AddColorButtons(Action<ColorSlugcatDialog> orig, ColorSlugcatDialog self)
        {
            orig(self);
            if (ModOptions.Instance.EnableRainMeadowArenaConfigExtension.Value && ModOptions.Instance.EnableSlugcatDisplay.Value && ModOptions.Instance.EnableLegacyIdeaSlugcatDisplay.Value)
                self.GetExtraSSMInterface().AddSlugcatDisplay(self.pages[0], self.bodyInterface!.pos + new Vector2(self.bodyInterface.PerPage * 80 + 80, -60), self.id);
            /*if (ModOptions.Instance.EnableRainMeadowArenaConfigExtension.Value && ModOptions.Instance.EnableSlugcatDisplay.Value && ModOptions.Instance.EnableLegacyIdeaSlugcatDisplay.Value && self.GetExtraSSMInterface().slugcatDisplay == null)
            {
                self.GetExtraSSMInterface().slugcatDisplay = new(self, self.pages[0], self.bodyInterface!.pos + new Vector2(self.bodyInterface.PerPage * 80 + 80, -60), new(45, 45), self.id);
                self.pages[0].subObjects.Add(self.GetExtraSSMInterface().slugcatDisplay);
            }*/
        }
        public static void ColorSlugcatDialog_RemoveColorButtons(Action<ColorSlugcatDialog> orig, ColorSlugcatDialog self)
        {
            orig(self);
            self.GetExtraSSMInterface().ClearSlugcatDisplay();
        }
        public static void ColorSlugcatDialog_AddColorInterface(Action<ColorSlugcatDialog> orig, ColorSlugcatDialog self)
        {
            bool defaultcolorNull = self.defaultColor == null;
            orig(self);
            if (!ModOptions.Instance.EnableRainMeadowArenaConfigExtension.Value) return;
            PreSlidersExtraInterface extraInterfaces = self.GetExtraSSMInterface();
            var mainPage = self.pages[0];

            //slider
            extraInterfaces.AddSlidersToID(mainPage, [self.hueSlider!, self.satSlider!, self.litSlider!], new(0f, 30f));
            var sliderPages = extraInterfaces.sliderPages;
            if (sliderPages!.PagesOn && defaultcolorNull)
            {
                self.defaultColor!.pos.y -= 30;
                self.MutualVerticalButtonBind(self.defaultColor, sliderPages.prevButton);
                self.MutualVerticalButtonBind(sliderPages.nextButton, self.litSlider);
                sliderPages.nextButton.MenuObjectBind(self.defaultColor, bottom: true);
                sliderPages.prevButton.MenuObjectBind(self.litSlider, top: true);
            }

            //slugcat display
            if (ModOptions.Instance.EnableSlugcatDisplay.Value)
                extraInterfaces.AddSlugcatDisplay(mainPage, self.bodyInterface!.pos + new Vector2(self.bodyInterface.PerPage * 80 + 80, -60), self.id);

            if (ModOptions.Instance.EnableHexCodeTypers.Value)
                extraInterfaces.AddHexInterface(mainPage, self.defaultColor!.pos + new Vector2(self.defaultColor.size.x + 10, 0),
                    (hsl) =>
                    {
                        self.ApplyHSL(hsl);
                        self.hueSlider.UpdateSliderValue();
                        self.satSlider.UpdateSliderValue();
                        self.litSlider.UpdateSliderValue();
                    });
            if (extraInterfaces.hexInterface == null && ModOptions.Instance.EnableHexCodeTypers.Value)
            {
                extraInterfaces.hexInterface = new(self, self.pages[0], new(self.defaultColor!.pos.x + self.defaultColor.size.x + 10, self.defaultColor.pos.y));
                extraInterfaces.hexInterface.OnSaveNewTypedColor += (hsl) => { self.ApplyHSL(hsl); self.hueSlider.UpdateSliderValue(); self.satSlider.UpdateSliderValue(); self.litSlider.UpdateSliderValue(); };
                self.pages[0].subObjects.Add(extraInterfaces.hexInterface);
            }
        }
        public static void ColorSlugcatDialog_RemoveColorInterface(Action<ColorSlugcatDialog> orig, ColorSlugcatDialog self)
        {
            self.GetExtraSSMInterface().ClearAllColorInterfaces(!ModOptions.Instance.EnableLegacyIdeaSlugcatDisplay.Value);
            orig(self);
        }
        public static void ColorSlugcatDialog_Update(Action<ColorSlugcatDialog> orig, ColorSlugcatDialog self)
        {
            orig(self);
            PreSlidersExtraInterface extraInterfaces = self.GetExtraSSMInterface();
            extraInterfaces.hexInterface?.LoadNewColor(self.GetHSL(), CustomColorModel.HSL);
            extraInterfaces.slugcatDisplay?.LoadNewHSLStringSlugcat(self.manager.rainWorld.progression.miscProgressionData.colorChoices[self.id.value]/*, ssM.slugcatColorOrder[ssM.slugcatPageIndex]*/);
        }
        public static void ColorSlugcatDialog_SlidersSetValue(Action<ColorSlugcatDialog, Slider, float> orig, ColorSlugcatDialog self, Slider slider, float f)
        {
            MenuToolObj.CustomSliderSetHSL(slider, f, self.GetHSL(), self.ApplyHSL);
            orig(self, slider, f);
        }
        public static float ColorSlugcatDialog_ValueOfSlider(Func<ColorSlugcatDialog, Slider, float> orig, ColorSlugcatDialog self, Slider slider)
        {
            if (MenuToolObj.CustomHSLValueOfSlider(slider, self.GetHSL(), out float f)) return f;
            return orig(self, slider);
        }
    }
}
