using System;

namespace Assets.Scripts.Model.Base
{
    public class Scatter : Symbol
    {
        public override bool IsScatter => true;

        public Scatter(UInt16 index = 12) : base("O", index) { }
    }
}
