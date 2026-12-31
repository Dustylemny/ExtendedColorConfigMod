using Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ColorConfig.MenuUI.ColorPresetUI
{
    public class SlugcatColorPresetList : RectangularMenuObject
    {
        public Camera camera;
        public FContainer itemMaskContainer;

        public SlugcatColorPresetList(Menu.Menu menu, MenuObject owner, Vector2 pos, Vector2 size) : base(menu, owner, pos, size)
        {
            myContainer = new();
            (owner?.Container ?? menu.container).AddChild(myContainer);
            itemMaskContainer = new();
            myContainer.AddChild(itemMaskContainer);
        }
    }
}
