using RWCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static ColorConfig.ColConversions;

namespace ColorConfig
{
    public static class ColorHelper
    {
        //conversion help
        public static Vector3 ConvertToDesiredColorSpace(CustomColorModel desired, Vector3 color, CustomColorModel colorColorModel)
        {
            if (desired == colorColorModel) return color;
            if (desired == CustomColorModel.HSL)
            {
                if (colorColorModel == CustomColorModel.RGB) return Custom.RGB2HSL(color.Vector32RGB());
                else return HSV2HSL(color);
            }
            else if (desired == CustomColorModel.HSV)
            {
                if (colorColorModel == CustomColorModel.RGB) return RGB2HSV(color.Vector32RGB());
                else return HSL2HSV(color);
            }
            else
            {
                if (colorColorModel == CustomColorModel.HSL) return HSL2RGB(color).RGB2Vector3();
                else return HSV2RGB(color).RGB2Vector3();
            }
        }

        // for pending hsl if pending hsl is from converted rgb or smth. this prevents the hue slider from jumping to 0 or 1 when it shouldn't. Example: originally have grey and you set darker grey in rgb, hue will remain the same
        public static Vector3 FixHSLExchangeWonkiness(Vector3 pendingHSL, Vector3 currentHSL)
        {
            if ((pendingHSL.y == 0 && pendingHSL.y == currentHSL.y) || pendingHSL.x == 0 && currentHSL.x == 1) return new(currentHSL.x, pendingHSL.y, pendingHSL.z);
            return pendingHSL;
        }
        public static string SetHSLSaveString(Vector3 hsl) => $"{hsl.x},{hsl.y},{hsl.z}";
        public static bool IsHexCodesSame(this string value, string newvalue, bool rGBA = false, bool capSensitive = false)
        {
            //assuming first and second are hexcodes
            string one = value.TrimStart('#');
            string two = newvalue.TrimStart('#');
            one = one.Substring(0, rGBA ? 8 : 6);
            two = two.Substring(0, rGBA ? 8 : 6);
            return one.Equals(two, capSensitive ? StringComparison.InvariantCulture : StringComparison.InvariantCultureIgnoreCase);
        }
        public static bool IfHexCodeValid(string? value, out Color result, bool rgba = false)
        {
            result = Color.black;
            if (value == null) return false;
            string val = value.TrimStart('#');
            return (val.Length == 6 || (rgba && val.Length == 8)) && ColorUtility.TryParseHtmlString("#" + val, out result);
        }
        public static Color RGBClamp01(Color color) => new(Mathf.Clamp01(color.r), Mathf.Clamp01(color.g), Mathf.Clamp01(color.b));
        public static Color Vector32RGB(this Vector3 vector) => new(vector.x, vector.y, vector.z);
        public static Vector3 RGB2Vector3(this Color color) => new(color.r, color.g, color.b);
        public static Vector3 HSL2Vector3(this HSLColor hSLColor) => new(hSLColor.hue, hSLColor.saturation, hSLColor.lightness);
        public static Vector3 RXHSl2Vector3(this RXColorHSL colorHSL) => new(colorHSL.h, colorHSL.s, colorHSL.l);
        public static HSLColor Vector32HSL(this Vector3 hsl) => new(hsl.x, hsl.y, hsl.z);
        public static RXColorHSL Vector32RXHSL(this Vector3 hsl) => new(hsl.x, hsl.y, hsl.z);

        //for rw clamp
        public static Vector3 RWIIIClamp(Vector3 iii, CustomColorModel colorSpace, out Vector3 hsl, bool shouldClampHue = true)
        {
            if (colorSpace == CustomColorModel.RGB)
            {
                Color col = Vector32RGB(iii);
                hsl = Custom.RGB2HSL(new(iii.x, iii.y, iii.z));
                if (hsl.z < MenuToolObj.hslClampMin.z)
                {
                    hsl = Vector3Clamp(hsl, MenuToolObj.hslClampMin, MenuToolObj.hslClampMax);
                    col = HSL2RGB(hsl);
                }
                return new(col.r, col.g, col.b);
            }
            if (colorSpace == CustomColorModel.HSV)
            {
                hsl = HSV2HSL(iii);
                if ((iii.x > MenuToolObj.hslClampMax.x && shouldClampHue) || hsl.z < MenuToolObj.hslClampMin.z)
                {
                    hsl = Vector3Clamp(hsl, MenuToolObj.hslClampMin, shouldClampHue ? MenuToolObj.hslClampMax : default);
                    return HSL2HSV(hsl);
                }
                return iii;
            }
            hsl = Vector3Clamp(iii, MenuToolObj.hslClampMin, shouldClampHue ? MenuToolObj.hslClampMax : default);
            return hsl;
        }
        public static Vector3 Vector3Clamp(Vector3 value, Vector3 min = default, Vector3 max = default)
        {
            min = min == default ? Vector3.zero : min;
            max = max == default ? Vector3.one : max;
            return new(Mathf.Clamp(value.x, min.x, max.x),
                Mathf.Clamp(value.y, min.y, max.y), Mathf.Clamp(value.z, min.z, max.z));
        }
    }
}
