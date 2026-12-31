using ColorConfig.ColorPresets;
using Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColorConfig.MenuUI.ColorPresetUI
{
    public class SlugcatSlotListButton : SlugcatColorPresetListItem
    {
        public string slugcatID;
        public List<ColorSlot> colorSlots;
        public FLabel slugcatNameLabel;
        public SlugcatSlotListButton(Menu.Menu menu, SlugcatColorPresetList owner, string slugcatID, List<ColorSlot> colorslots, Vector2 pos, Vector2 size) : base(menu, owner, pos, size)
        {
           this.slugcatID = slugcatID;
           colorSlots = colorslots;

            slugcatNameLabel = new(RWCustom.Custom.GetFont(), ExtEnumBase.TryParse(typeof(SlugcatStats.Name), slugcatID, false, out var name) ? name.ToString() : slugcatID)
            {
                color = Color.white,
                anchorX = 0f,
                anchorY = 0.5f,
                alpha = 1f
            };
        }
    }
}
