using ColorConfig.Hooks;
using ColorConfig.MenuUI.Objects;
using Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColorConfig.WeakUITable
{
    public class PreSlidersExtraInterface
    {
        //interface -> editors for colors
        //ownership
        private readonly Menu.Menu menu;
        public SliderIDGroup[] sliderIDGroups = [..ColorConfigHooks.SSMSliderIDGroups];

        //interfaces
        public HexInterface? hexInterface;
        public SlugcatDisplay? slugcatDisplay;
        public SliderPages? sliderPages;
        //Legacy versions stuff
        public OOOSliders? extraSliders;
        public MultipleHexInterface? legacyHexInterface;

        public PreSlidersExtraInterface(Menu.Menu menu) => this.menu = menu;
        public bool AddSlugcatDisplay(MenuObject owner, Vector2 pos, SlugcatStats.Name name)
        {
            if (slugcatDisplay != null) return false;
            slugcatDisplay = new(menu, owner, pos, new(45f, 45f), name);
            owner.subObjects.Add(slugcatDisplay);
            return true;
        }
        public bool AddSlidersToID(MenuObject owner, Slider[] sliders, Vector2 pageButtonOffset)
        {
            if (sliderPages != null) return false;

            sliderPages = new(menu, owner, sliders, extraSliders != null ? [sliderIDGroups[0]] : sliderIDGroups, pageButtonOffset)
            {
                copyPaste = ModOptions.Instance.CopyPasteForSliders.Value,
                ShowValues = ModOptions.ShowVisual,
                RoundingType = ModOptions.Instance.SliderRounding.Value,
                DecimalCount = ModOptions.DeCount,
            };
            owner.subObjects.Add(sliderPages);
            sliderPages.PopulatePage(sliderPages.CurrentOffset);
            return true;

        }
        public bool AddExtraSliders(MenuObject owner, Vector2 pos, Vector2 sliderOffset, Vector2 size)
        {
            if (extraSliders != null) return false;

            extraSliders = new(menu, owner, pos, sliderOffset, size, sliderIDGroups.Exclude(0));
            var pages = extraSliders.oOOPages;
            pages.ShowValues = ModOptions.ShowVisual;
            pages.copyPaste = ModOptions.Instance.CopyPasteForSliders.Value;
            pages.RoundingType = ModOptions.Instance.SliderRounding.Value;
            pages.DecimalCount = ModOptions.DeCount;
            owner.subObjects.Add(extraSliders);
            return true;

        }
        public bool AddHexInterface(MenuObject owner, Vector2 pos, Action<Vector3> OnNewTypedColor)
        {
            if (hexInterface != null) return false;
            hexInterface = new(menu, owner, pos);
            hexInterface.OnSaveNewTypedColor += OnNewTypedColor;
            owner.subObjects.Add(hexInterface);
            return true;
        }
        public bool AddMultipleHexInterface(MenuObject owner, Vector2 pos, List<string> names, Action<Vector3, int> applyChanges, int boxPerPage = 2)
        {
            if (legacyHexInterface != null) return false;
            legacyHexInterface = new(menu, owner, pos, names, boxPerPage);
            legacyHexInterface.ApplyChanges += applyChanges;
            owner.subObjects.Add(legacyHexInterface);
            return true;
        }
        public void ClearSlugcatDisplay()
        {
            slugcatDisplay?.ClearMenuObject();
            slugcatDisplay = null;
        }
        public void ClearAllColorInterfaces(bool clearDisplay)
        {
            extraSliders?.ClearMenuObject();
            extraSliders = null;
            sliderPages?.ClearMenuObject();
            sliderPages = null;

            if (clearDisplay)
                ClearSlugcatDisplay();

            hexInterface?.ClearMenuObject();
            hexInterface = null;

            legacyHexInterface?.ClearMenuObject();
            legacyHexInterface = null;

        }
    }
}
