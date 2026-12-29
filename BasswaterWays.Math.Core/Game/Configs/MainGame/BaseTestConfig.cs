using System.Collections.Generic;
using Assets.Scripts.Model.Base;

namespace Assets.Scripts.Configs.MainGame
{
	public class BaseTestConfig : BaseDefaultConfig
	{
		public override string Description => "Test config";

        public override IReadOnlyDictionary<ColorMask, double> MarkerMaskWeights => new Dictionary<ColorMask, double>
        {
            { ColorMask.None, 53 },
            { ColorMask.Red, 2 },
            { ColorMask.Green, 5 },
            { ColorMask.Blue, 5 },
            { ColorMask.Red | ColorMask.Green, 6 },
            { ColorMask.Red | ColorMask.Blue, 6 },
            { ColorMask.Green | ColorMask.Blue, 6 },
            { ColorMask.All, 6 },
        };

        // Conditional chances for the exact mask. This trial profile gives any bonus about once in 124 spins.
        public override IReadOnlyDictionary<ColorMask, double> TriggerProbabilityByMask => new Dictionary<ColorMask, double>
        {
            { ColorMask.Red, 0.02 },
            { ColorMask.Green, 0.02 },
            { ColorMask.Blue, 0.02 },
            { ColorMask.Red | ColorMask.Green, 0.02 },
            { ColorMask.Red | ColorMask.Blue, 0.02 },
            { ColorMask.Green | ColorMask.Blue, 0.02 },
            { ColorMask.All, 0.02 },
        };

        // Prize in multiples of the total bet -> relative weight.
        public override Dictionary<double, double> FishPrizeWeights
            => new Dictionary<double, double>
            {
                { 2, 1200 },
                { 5, 1200 },
                { 10, 1200 },
                { 15, 800 },
                { 20, 600 },
                { 25, 200 },
                { 50, 200 },
                { 2000, 1 },
            };

		public override string[] ReelsConfig => new string[]
		{
	"A:3,B:3,C:3,D:3,E:5,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,1,0,0;B:2,1,0,0;C:2,1,0,0;D:2,1,0,0;E:2,1,0,0;F:2,1,0,0;G:2,1,0,0;H:2,1,0,0;I:2,1,0,0;J:2,1,0,0",
	"A:3,B:3,C:3,D:3,E:5,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,1,0,0;B:2,1,0,0;C:2,1,0,0;D:2,1,0,0;E:2,1,0,0;F:2,1,0,0;G:2,1,0,0;H:2,1,0,0;I:2,1,0,0;J:2,1,0,0",
	"A:3,B:3,C:3,D:3,E:5,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,1,0,0;B:2,1,0,0;C:2,1,0,0;D:2,1,0,0;E:2,1,0,0;F:2,1,0,0;G:2,1,0,0;H:2,1,0,0;I:2,1,0,0;J:2,1,0,0",
	"A:3,B:3,C:3,D:3,E:5,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,1,0,0;B:2,1,0,0;C:2,1,0,0;D:2,1,0,0;E:2,1,0,0;F:2,1,0,0;G:2,1,0,0;H:2,1,0,0;I:2,1,0,0;J:2,1,0,0",
	"A:3,B:3,C:3,D:3,E:5,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,1,0,0;B:2,1,0,0;C:2,1,0,0;D:2,1,0,0;E:2,1,0,0;F:2,1,0,0;G:2,1,0,0;H:2,1,0,0;I:2,1,0,0;J:2,1,0,0",
		};






		public override bool ShuffleReelSequences => false;
	}
}
