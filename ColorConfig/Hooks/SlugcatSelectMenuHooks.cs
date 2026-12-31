using ColorConfig.MenuUI.Objects;
using ColorConfig.WeakUITable;
using Menu;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColorConfig.Hooks
{
    public static partial class ColorConfigHooks
    {
        public static void SlugcatSelectMenu_Hooks()
        {
            try
            {
                On.Menu.SlugcatSelectMenu.AddColorButtons += On_SlugcatSelectMenu_AddColorButtons;
                On.Menu.SlugcatSelectMenu.RemoveColorButtons += On_SlugcatSelectMenu_RemoveColorButtons;
                On.Menu.SlugcatSelectMenu.AddColorInterface += On_SlugcatSelectMenu_AddColorInterface;
                On.Menu.SlugcatSelectMenu.RemoveColorInterface += On_SlugcatSelectMenu_RemoveColorInterface;
                On.Menu.SlugcatSelectMenu.Update += On_SlugcatSelectMenu_Update;
                On.Menu.SlugcatSelectMenu.ValueOfSlider += On_SlugcatSelectMenu_ValueOfSlider;
                On.Menu.SlugcatSelectMenu.SliderSetValue += On_SlugcatSelectMenu_SliderSetValue;
                ColorConfigMod.DebugLog("Sucessfully extended color interface for slugcat select menu!");
            }
            catch (Exception ex)
            {
                ColorConfigMod.DebugException("Failed to initialize slugcat select menu hooks", ex);
            }
        }
        //unclamphue
        public static void IL_SlugcatSelectMenu_SliderSetValue(ILContext il)
        {
            ILCursor c = new(il);
            if (!c.TryGotoNext(MoveType.After, x => x.MatchCallOrCallvirt<Slider>("get_value")))
            {
                ColorConfigMod.DebugLog("Failed to find Slider.get_value call in SlugcatSelectMenu.SliderSetValue");
                return;
            }
        }
        //basic
        public static void On_SlugcatSelectMenu_AddColorButtons(On.Menu.SlugcatSelectMenu.orig_AddColorButtons orig, SlugcatSelectMenu self)
        {
            orig(self);
            if (ModOptions.Instance.EnableSlugcatDisplay.Value && ModOptions.Instance.EnableLegacyIdeaSlugcatDisplay.Value)
            {
                Vector2 vector = new(1000 - (1366 - self.manager.rainWorld.options.ScreenSize.x) / 2, self.manager.rainWorld.options.ScreenSize.y - 100);
                vector.y -= (ModManager.JollyCoop ? 40 : 0) + (self.colorInterface != null ? self.colorInterface.bodyColors.Length * 40 : 0);
                self.GetExtraSSMInterface().AddSlugcatDisplay(self.pages[0], new(vector.x + 140, vector.y + 40), self.StorySlugcat());
            }
           /*if (ModOptions.Instance.EnableSlugcatDisplay.Value && ModOptions.Instance.EnableLegacyIdeaSlugcatDisplay.Value && self.GetExtraSSMInterface().slugcatDisplay == null)
            {
                  Vector2 vector = new(1000 - (1366 - self.manager.rainWorld.options.ScreenSize.x) / 2, self.manager.rainWorld.options.ScreenSize.y - 100);
                vector.x = 
                vector.y -= (ModManager.JollyCoop ? 40 : 0) + (self.colorInterface != null ? self.colorInterface.bodyColors.Length * 40 : 0);
                self.GetExtraSSMInterface().slugcatDisplay = new(self, self.pages[0], new(vector.x + 140, vector.y + 40), new(45f, 45f), self.StorySlugcat());
                self.pages[0].subObjects.Add(self.GetExtraSSMInterface().slugcatDisplay);
            }*/
        }
        public static void On_SlugcatSelectMenu_RemoveColorButtons(On.Menu.SlugcatSelectMenu.orig_RemoveColorButtons orig, SlugcatSelectMenu self)
        {
            //self.TryFixColorChoices(self.StorySlugcat());
            orig(self);
            self.GetExtraSSMInterface().ClearSlugcatDisplay();
        }
        public static void On_SlugcatSelectMenu_AddColorInterface(On.Menu.SlugcatSelectMenu.orig_AddColorInterface orig, SlugcatSelectMenu self)
        {
            orig(self);
            var ssminterface = self.GetExtraSSMInterface();
            var mainPage = self.pages[0];
            //sliders
            if (ModOptions.ShouldAddSSMLegacySliders)
            {
                ssminterface.AddExtraSliders(mainPage, self.defaultColorButton.pos + new Vector2(0, -40), new(0, -40), new(200, 40));
                self.MutualVerticalButtonBind(ssminterface.extraSliders!.sliderO, self.defaultColorButton);
                self.MutualVerticalButtonBind(self.nextButton, ssminterface.extraSliders.oOOPages.PagesOn ? ssminterface.extraSliders.oOOPages.prevButton : ssminterface.extraSliders.sliderOOO);
            }
            if (ssminterface.AddSlidersToID(mainPage, [self.hueSlider, self.satSlider, self.litSlider], new(0, 25)) && ssminterface.sliderPages!.PagesOn)
            {
                self.defaultColorButton.pos.y -= 40;
                self.MutualVerticalButtonBind(self.defaultColorButton, ssminterface.sliderPages.prevButton);
                self.MutualVerticalButtonBind(ssminterface.sliderPages.nextButton, self.litSlider);
                ssminterface.sliderPages.nextButton.MenuObjectBind(self.defaultColorButton, bottom: true);
                ssminterface.sliderPages.prevButton.MenuObjectBind(self.litSlider, top: true);
            }

            //slugcat display
            if (ModOptions.Instance.EnableSlugcatDisplay.Value)
                ssminterface.AddSlugcatDisplay(mainPage, new(self.satSlider.pos.x + 140, self.satSlider.pos.y + 80), self.StorySlugcat());

            //hexinterface
            if (!ModOptions.Instance.EnableHexCodeTypers.Value) return;
            if (ModOptions.Instance.EnableLegacyHexCodeTypers.Value)
            {
                ssminterface.AddMultipleHexInterface(mainPage, self.defaultColorButton.pos + new Vector2(self.defaultColorButton.size.x + 10, 0), PlayerGraphics.ColoredBodyPartList(self.StorySlugcat()),
                    (hsl, bodyNum) =>
                    {
                        self.SaveHSLString_Story_Int(bodyNum, hsl);
                        ssminterface.sliderPages?.LoadMethodToAllSliders((s, i) => { s.UpdateSliderValue(); });
                        self.colorInterface?.UpdateInterfaceColor(bodyNum);
                    });
                return;
            }
            if (ssminterface.AddHexInterface(mainPage, self.defaultColorButton.pos + new Vector2(self.defaultColorButton.size.x + 10, 0),
                (hsl) =>
                {
                    self.SaveHSLString_Story(hsl);
                    ssminterface.sliderPages?.LoadMethodToAllSliders((s, i) => { s.UpdateSliderValue(); });
                }))
            {
                var hexInterface = ssminterface.hexInterface;
                hexInterface!.elementWrapper.MenuObjectBind(ssminterface.sliderPages?.PagesOn == true ? ssminterface.sliderPages.nextButton : self.litSlider, top: true);
                hexInterface.elementWrapper.MenuObjectBind(ssminterface.extraSliders != null ? ssminterface.extraSliders.sliderO : self.nextButton, bottom: true);
            }

        }
        public static void On_SlugcatSelectMenu_RemoveColorInterface(On.Menu.SlugcatSelectMenu.orig_RemoveColorInterface orig, SlugcatSelectMenu self)
        {
            orig(self);
            //self.TryFixColorChoices(self.StorySlugcat());
            self.GetExtraSSMInterface().ClearAllColorInterfaces(!ModOptions.Instance.EnableLegacyIdeaSlugcatDisplay.Value);
        }
        public static void On_SlugcatSelectMenu_Update(On.Menu.SlugcatSelectMenu.orig_Update orig, SlugcatSelectMenu self)
        {
            orig(self);
            var extraInterfaces = self.GetExtraSSMInterface();
            extraInterfaces.hexInterface?.LoadNewColor(self.SlugcatSelectMenuHSL(), CustomColorModel.HSL);
            extraInterfaces.legacyHexInterface?.LoadNewColors(self.SlugcatSelectMenuHSLs(), CustomColorModel.HSL);
            extraInterfaces.slugcatDisplay?.LoadNewHSLStringSlugcat(self.manager.rainWorld.progression.miscProgressionData.colorChoices[self.StorySlugcat().value]/*, ssM.slugcatColorOrder[ssM.slugcatPageIndex]*/);
        }
        public static float On_SlugcatSelectMenu_ValueOfSlider(On.Menu.SlugcatSelectMenu.orig_ValueOfSlider orig, SlugcatSelectMenu self, Slider slider)
        {
            if (MenuToolObj.CustomHSLValueOfSlider(slider, self.SlugcatSelectMenuHSL(), out float f))
                return f;
            return orig(self, slider);
        }
        public static void On_SlugcatSelectMenu_SliderSetValue(On.Menu.SlugcatSelectMenu.orig_SliderSetValue orig, SlugcatSelectMenu self, Slider slider, float f)
        {
            MenuToolObj.CustomSliderSetHSL(slider, f, self.SlugcatSelectMenuHSL(), self.SaveHSLString_Story);
            orig(self, slider, f);
        }
        public static void AddExtraSSMInterfaces(SlugcatSelectMenu ssM, PreSlidersExtraInterface extraSSMInterfaces, SlugcatStats.Name name)
        {
            //extra sliders
            var sliderOOOIDGroups = SSMSliderIDGroups;
            /*if (ModOptions.ShouldAddSSMLegacySliders && extraSSMInterfaces.legacySliders == null)
            {
                extraSSMInterfaces.legacySliders = new(ssM, ssM.pages[0], ssM.defaultColorButton.pos + new Vector2(0, -40), new(0, -40), new(200, 40), [.. sliderOOOIDGroups.Exclude(0)], showValue: ModOptions.ShowVisual, rounding: ModOptions.Instance.SliderRounding.Value, dec: ModOptions.DeCount);
                ssM.pages[0].subObjects.Add(extraSSMInterfaces.legacySliders);
                ssM.MutualVerticalButtonBind(extraSSMInterfaces.legacySliders.sliderO, ssM.defaultColorButton);
                ssM.MutualVerticalButtonBind(ssM.nextButton, extraSSMInterfaces.legacySliders.oOOPages.PagesOn ? extraSSMInterfaces.legacySliders.oOOPages.prevButton : extraSSMInterfaces.legacySliders.sliderOOO);
            }*/
            /*if (extraSSMInterfaces.sliderPages == null)
            {
                extraSSMInterfaces.sliderPages = new(ssM, ssM.pages[0], [ssM.hueSlider, ssM.satSlider, ssM.litSlider], extraSSMInterfaces.legacySliders != null ? [sliderOOOIDGroups[0]] : [..sliderOOOIDGroups], new(0, 25))
                {
                    showValues = ModOptions.ShowVisual,
                    roundingType = ModOptions.Instance.SliderRounding.Value,
                    DecimalCount = ModOptions.DeCount,
                };
                ssM.pages[0].subObjects.Add(extraSSMInterfaces.sliderPages);
                extraSSMInterfaces.sliderPages.PopulatePage(extraSSMInterfaces.sliderPages.CurrentOffset);
                if (extraSSMInterfaces.sliderPages.PagesOn)
                {
                    ssM.defaultColorButton.pos.y -= 40;
                    ssM.MutualVerticalButtonBind(ssM.defaultColorButton, extraSSMInterfaces.sliderPages.prevButton);
                    ssM.MutualVerticalButtonBind(extraSSMInterfaces.sliderPages.nextButton, ssM.litSlider);
                    extraSSMInterfaces.sliderPages.nextButton.MenuObjectBind(ssM.defaultColorButton, bottom: true);
                    extraSSMInterfaces.sliderPages.prevButton.MenuObjectBind(ssM.litSlider, top: true);
                }
            }*/

            //nonsliders
            /*if (ModOptions.Instance.EnableSlugcatDisplay.Value && extraSSMInterfaces.slugcatDisplay == null)
            {
                extraSSMInterfaces.slugcatDisplay = new(ssM, ssM.pages[0], new(ssM.satSlider.pos.x + 140, ssM.satSlider.pos.y + 80), new(45f, 45f), name);
                ssM.pages[0].subObjects.Add(extraSSMInterfaces.slugcatDisplay);
            }*/
            if (ModOptions.Instance.EnableHexCodeTypers.Value)
            {
                if (ModOptions.Instance.EnableLegacyHexCodeTypers.Value && extraSSMInterfaces.legacyHexInterface == null)
                {
                    extraSSMInterfaces.legacyHexInterface = new(ssM, ssM.pages[0], ssM.defaultColorButton.pos + new Vector2(ssM.defaultColorButton.size.x + 10, 0), PlayerGraphics.ColoredBodyPartList(name));
                    extraSSMInterfaces.legacyHexInterface.ApplyChanges += (hsl, bodyNum) =>
                        {
                            ssM.SaveHSLString_Story_Int(bodyNum, hsl);
                            ssM.hueSlider.UpdateSliderValue();
                            ssM.satSlider.UpdateSliderValue();
                            ssM.litSlider.UpdateSliderValue();
                            ssM.colorInterface?.UpdateInterfaceColor(bodyNum);
                        };
                    ssM.pages[0].subObjects.Add(extraSSMInterfaces.legacyHexInterface);
                };

                if (extraSSMInterfaces.legacyHexInterface == null && extraSSMInterfaces.hexInterface == null)
                {
                    extraSSMInterfaces.hexInterface = new(ssM, ssM.pages[0], ssM.defaultColorButton.pos + new Vector2(ssM.defaultColorButton.size.x + 10, 0));
                    extraSSMInterfaces.hexInterface.OnSaveNewTypedColor += (hsl) => { ssM.SaveHSLString_Story(hsl); ssM.hueSlider.UpdateSliderValue(); ssM.satSlider.UpdateSliderValue(); ssM.litSlider.UpdateSliderValue(); };
                    ssM.pages[0].subObjects.Add(extraSSMInterfaces.hexInterface);
                    extraSSMInterfaces.hexInterface.elementWrapper.MenuObjectBind(extraSSMInterfaces.sliderPages?.PagesOn == true ? extraSSMInterfaces.sliderPages.nextButton : ssM.litSlider, top: true);
                    extraSSMInterfaces.hexInterface.elementWrapper.MenuObjectBind(extraSSMInterfaces.extraSliders != null ? extraSSMInterfaces.extraSliders.sliderO : ssM.nextButton, bottom: true);
                }
            }
        }
        
        public static void RemoveExtraSSMInterface_ColorInterface(SlugcatSelectMenu ssM, PreSlidersExtraInterface extraInterfaces)
        {
            ssM.pages[0].ClearMenuObject(ref extraInterfaces.extraSliders);
            ssM.pages[0].ClearMenuObject(ref extraInterfaces.sliderPages);
            if (!ModOptions.Instance.EnableLegacyIdeaSlugcatDisplay.Value)
            {
                ssM.pages[0].ClearMenuObject(ref extraInterfaces.slugcatDisplay);
            }
            ssM.pages[0].ClearMenuObject(ref extraInterfaces.hexInterface);
            ssM.pages[0].ClearMenuObject(ref extraInterfaces.legacyHexInterface);
        }
        public static List<SliderIDGroup> SSMSliderIDGroups
        {
            get
            {
                List<SliderIDGroup> result = [];
                SmallUtils.AddSSMSliderIDGroups(result, ModOptions.ShouldRemoveHSLSliders);
                return result;
            }
        }

    }
}
