using Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColorConfig.MenuUI.ColorPresetUI
{
    public class SlugcatColorPresetListItem : RectangularMenuObject
    {
        public SlugcatColorPresetList listOwner;
        public SlugcatColorPresetListItem(Menu.Menu menu, SlugcatColorPresetList owner, Vector2 pos, Vector2 size) : base(menu, owner, pos, size)
        {
            listOwner = owner;
            myContainer = new();
            listOwner.itemMaskContainer.AddChild(myContainer);
        }
    }
}
