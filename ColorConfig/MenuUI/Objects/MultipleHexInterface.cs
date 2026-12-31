using Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ColorConfig.MenuUI.Objects
{
    public class MultipleHexInterface : PositionedMenuObject
    {
        private int currentOffset;
        private readonly int perPage;
        private readonly List<string> names;
        public SymbolButton nextBtn, prevBtn;
        public HexInterface[] hexBoxes;
        public event Action<Vector3, int> ApplyChanges;
        public readonly CustomColorModel colorModel;
        public int CurrentOffset
        {
            get => currentOffset;
            private set => currentOffset = Mathf.Clamp(value, 0, (names != null && names.Count > 0) ? ((names.Count - 1) / perPage) : 0);
        }
        public bool PagesOn => names.Count > perPage;

        public MultipleHexInterface(Menu.Menu menu, MenuObject owner, Vector2 pos, List<string> names, int perPage = 2, CustomColorModel customColorModel = CustomColorModel.HSL) : base(menu, owner, pos)
        {
            colorModel = customColorModel;
            this.perPage = perPage;
            this.names = names;
            if (PagesOn)
                ActivateButtons();
            PopulatePage(CurrentOffset);
        }
        public void LoadNewColors(List<Vector3> colors, CustomColorModel customColorModel)
        {
            for (int i = 0; i < hexBoxes.Length; i++)
            {
                int actualColorIndex = GetActualColorIndex(i);
                hexBoxes[i].LoadNewColor(colors.ValueOrDefault(actualColorIndex), customColorModel);
            }
        }
        public void TrySaveColor(int indexOfHexBox, Vector3 color)
        {
            int colorIndex = GetActualColorIndex(indexOfHexBox);
            ApplyChanges(color, colorIndex);
        }
        private int GetActualColorIndex(int index) => index + CurrentOffset * perPage;
        private HexInterface AddHexInterface(int index)
        {
            var hextyper = new HexInterface(menu, this, new Vector2((70 * index + (PagesOn ? 34 : 0)), 0f), colorModel);
            hextyper.OnSaveNewTypedColor += hsl => TrySaveColor(index, hsl);
            UpdateHexInterfaceDescription(hextyper, index);
            return hextyper;
        }
        private void UpdateHexInterfaceDescription(HexInterface hex, int index)
        {
            hex.hexTyper.description = menu.Translate("Type in hex code for <BODYNAME>").Replace("<BODYNAME>", menu.Translate(names[GetActualColorIndex(index)]));
        }
        public void PopulatePage(int offset)
        {
            CurrentOffset = offset;
            int amountOfBoxes = Mathf.Min(names.Count - CurrentOffset * perPage, perPage);
            if (hexBoxes == null || amountOfBoxes != hexBoxes.Length)
            {
                for (int i = 0; i < hexBoxes?.Length; i++)
                    hexBoxes[i].ClearMenuObject();
                hexBoxes = new HexInterface[amountOfBoxes];
                MenuObject toBindWith = null;
                for (int i = 0; i < hexBoxes.Length; i++)
                {
                    HexInterface hexTypeBox = hexBoxes[i] = AddHexInterface(i);
                    subObjects.Add(hexTypeBox);
                    menu.MutualMenuObjectBind(toBindWith, hexTypeBox.elementWrapper, true, false);
                    toBindWith = hexTypeBox.elementWrapper;
                }
            }
            else
                for (int i = 0; i < hexBoxes.Length; i++)
                    UpdateHexInterfaceDescription(hexBoxes[i], i);
            UpdateButtonSelectable();
        }
        public void ActivateButtons()
        {
            if (prevBtn == null)
                subObjects.Add(prevBtn = new(menu, this, "Menu_Symbol_Arrow", "PREVPAGE_HEXBOXES_DUSTY", Vector2.zero));
            if (nextBtn == null)
                subObjects.Add(nextBtn = new(menu, this, "Menu_Symbol_Arrow", "NEXTPAGE_HEXBOXES_DUSTY", new Vector2((perPage * 70) + 34, 0f)));
            prevBtn.symbolSprite.rotation = 270f;
            nextBtn.symbolSprite.rotation = 90f;
            UpdateButtonSelectable();
        }
        public void UpdateButtonSelectable()
        {
            if (hexBoxes != null && hexBoxes.Length != 0)
            {
                menu.MutualMenuObjectBind(prevBtn, hexBoxes[0].elementWrapper, true, false);
                menu.MutualMenuObjectBind(hexBoxes[hexBoxes.Length - 1].elementWrapper, nextBtn, true, false);
                return;
            }
            menu.MutualMenuObjectBind(prevBtn, nextBtn, true, false);
        }
        public override void Singal(MenuObject sender, string message)
        {
            base.Singal(sender, message);
            if (message == "PREVPAGE_HEXBOXES_DUSTY")
            {
                menu.PlaySound(SoundID.MENU_Button_Standard_Button_Pressed);
                PopulatePage(SmallUtils.TryGoToPrevPage(names.Count, CurrentOffset, perPage));
            }
            bool flag2 = message == "NEXTPAGE_HEXBOXES_DUSTY";
            if (message == "NEXTPAGE_HEXBOXES_DUSTY")
            {
                menu.PlaySound(SoundID.MENU_Button_Standard_Button_Pressed);
                PopulatePage(SmallUtils.TryGoToNextPage(names.Count, CurrentOffset, perPage));
            }
        }
    }
}
