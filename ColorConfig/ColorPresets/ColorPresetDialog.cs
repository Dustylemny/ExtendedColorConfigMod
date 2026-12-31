using ColorConfig.MenuUI.ColorPresetUI;
using Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ColorConfig.ColorPresets
{
    public class ColorPresetDialog : Dialog
    {
        public ColorPreset? selectedColorPreset;
        public SelectColorPresetPage colorPresetsPage;
        public EditColorPresetPage editColorPresetPage;
        public RoundedRect colorPresetDescriptionRect;
        public ColorPresetDialog(ProcessManager manager) : base(manager)
        {
            ColorPresetManager.Load();
            darkSprite.alpha = 0.7f;
            float middleX = manager.rainWorld.screenSize.x * 0.5f, middleY = manager.rainWorld.screenSize.y * 0.5f,
                sizeX = manager.rainWorld.screenSize.x * 0.6f,
                sizeY = manager.rainWorld.screenSize.y * 0.7f;
            float sizeOfSelect = sizeX * 0.65f, sizeOfEdit = sizeX * 0.35f, totalSize = sizeOfSelect + sizeOfEdit + 20;

            var mainPage = pages[0];

            roundedRect = new(this, mainPage, new(middleX - totalSize * 0.5f, middleY - sizeY * 0.5f), new(sizeOfSelect, sizeY), true)
            {
                fillAlpha = 0.75f
            };
            colorPresetsPage = new(this, roundedRect, new(0, 0), roundedRect.size);
            roundedRect.subObjects.Add(colorPresetsPage);

            colorPresetDescriptionRect = new(this, mainPage, new(roundedRect.pos.x + roundedRect.size.x + 20, roundedRect.pos.y), new(sizeOfEdit, sizeY), true)
            {
                fillAlpha = 0.75f
            };
            editColorPresetPage = new(this, colorPresetDescriptionRect, new(0, 0), colorPresetDescriptionRect.size);
            colorPresetDescriptionRect.subObjects.Add(editColorPresetPage);


            mainPage.subObjects.AddRange([roundedRect, colorPresetDescriptionRect]);
        }
        public void GetNewPreset(ColorPreset newColorPreset)
        {
            if (newColorPreset == selectedColorPreset) return;
        }
        public override void ShutDownProcess()
        {
            base.ShutDownProcess();
            ColorPresetManager.Save();
        }
        public override void Singal(MenuObject sender, string message)
        {
            base.Singal(sender, message);
            if (message == "BACK")
            {
                PlaySound(SoundID.MENU_Remove_Level);
                manager.StopSideProcess(this);
            }
        }

    }
}
