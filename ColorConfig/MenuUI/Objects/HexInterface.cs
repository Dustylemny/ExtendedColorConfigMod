using Menu;
using Menu.Remix;
using Menu.Remix.MixedUI;
using RWCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ColorConfig.MenuUI.Objects
{
    public class HexInterface : PositionedMenuObject, ICopyPasteConfig
    {
        public MenuTabWrapper tabWrapper;
        public UIelementWrapper elementWrapper;
        public OpTextBox hexTyper;
        private string lastValue;
        private Vector3 currentColor, prevColor;
        private Vector3? pendingColor;
        public readonly CustomColorModel currentColorModel = CustomColorModel.HSL;
        public event Func<Color, Vector3>? OnClampColor = null;
        public event Action<Vector3>? OnSaveNewTypedColor = null;
        public Func<Color, Vector3> ClampColorFromHex => OnClampColor ?? ClampColorFromHexFallback;
        public bool ShouldCopyPaste => hexTyper.MouseOver || hexTyper.Focused;
        public string? Clipboard { get => ClipboardManager.Clipboard?.Trim(); set => ClipboardManager.Clipboard = value; }
        public HexInterface(Menu.Menu menu, MenuObject owner, Vector2 pos, CustomColorModel colorModel = CustomColorModel.HSL) : base(menu, owner, pos)
        {
            tabWrapper = new(menu, this);
            elementWrapper = new(tabWrapper, hexTyper = new OpTextBox(new Configurable<string>(""), Vector2.zero, 60)
            {
                maxLength = 6
            });
            lastValue = "";
            currentColorModel = colorModel;
            subObjects.Add(tabWrapper);
        }
        private void OnTypedHexApproved(Color rgbFromHex)
        {
            Vector3 vec = ClampColorFromHex(rgbFromHex);
            hexTyper.value = ColorHelper.ConvertToDesiredColorSpace(CustomColorModel.RGB, vec, currentColorModel).Vector32RGB().RGB2Hex();
            lastValue = hexTyper.value;
            pendingColor = prevColor = currentColor = vec;
        }
        private void HexTyperValueChanged()
        {
            if (!ColorHelper.IfHexCodeValid(hexTyper.value, out Color hexCol))
            {
                ColorConfigMod.DebugLog($"Failed to parse from new value \"{hexTyper.value}\", reverting to \"{lastValue}\"");
                hexTyper.value = lastValue;
                return;
            }
            OnTypedHexApproved(hexCol);
        }
        public Vector3 ClampColorFromHexFallback(Color rgbFromHex)
        {
            if (currentColorModel == CustomColorModel.HSL)
            {
                ColorHelper.RWIIIClamp(rgbFromHex.RGB2Vector3(), CustomColorModel.RGB, out Vector3 newClampedHSL);
                return ColorHelper.FixHSLExchangeWonkiness(newClampedHSL, currentColor);
            }
            return ColorHelper.ConvertToDesiredColorSpace(currentColorModel, rgbFromHex.RGB2Vector3(), CustomColorModel.RGB);
        }
        public void LoadNewColor(Vector3 color, CustomColorModel customColorModel)
        {
            currentColor = ColorHelper.ConvertToDesiredColorSpace(currentColorModel, color, customColorModel);
        }
        public void TryCallForSave()
        {
            if (OnSaveNewTypedColor == null || pendingColor == null) return;
            OnSaveNewTypedColor.Invoke(pendingColor.Value);
            pendingColor = null;
        }
        public override void Update()
        {
            base.Update();
            if (prevColor != currentColor)
            {
                hexTyper.value = ColorHelper.ConvertToDesiredColorSpace(CustomColorModel.RGB, currentColor, currentColorModel).Vector32RGB().RGB2Hex();
                lastValue = hexTyper.value;
                ColorConfigMod.DebugLog($"Color changed, new hex: {hexTyper.value}");
                prevColor = currentColor;
                pendingColor = null; //override
            }
            if (!hexTyper.held && hexTyper.value != lastValue)
                HexTyperValueChanged();

            TryCallForSave();
        }
        public string? Copy()
        {
            menu.PlaySound(SoundID.MENU_Player_Join_Game);
            return hexTyper.value;
        }
        public void Paste(string? clipboard)
        {
            if (clipboard == null || !ColorHelper.IfHexCodeValid(clipboard, out Color fromPaste) || hexTyper.value.IsHexCodesSame(clipboard))
            {
                menu.PlaySound(SoundID.MENU_Greyed_Out_Button_Clicked);
                return;
            }
            OnTypedHexApproved(fromPaste);
            menu.PlaySound(SoundID.MENU_Switch_Page_In);
            /*ClampHex.Invoke(this, fromPaste);
            shouldSaveNewTypedColor = true;
            lastValue = hexTyper.value;
            menu.PlaySound(SoundID.MENU_Switch_Page_In);*/
        }
    }
}
