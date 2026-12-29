using System;

namespace Assets.Scripts.Model.Base
{
    [Flags]
    public enum ColorMask : byte
    {
        None = 0,
        Red = 1,
        Green = 2,
        Blue = 4,
        All = Red | Green | Blue
    }

    internal static class ColorMasks
    {
        public const int Count = (int)ColorMask.All + 1;

        public static int CountColors(this ColorMask mask)
        {
            int bits = (int)mask;
            return (bits & 1) + ((bits >> 1) & 1) + ((bits >> 2) & 1);
        }
    }
}
