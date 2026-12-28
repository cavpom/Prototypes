using System.Collections.Generic;

namespace Assets.Scripts.Configs.MainGame
{
	public class BaseTestConfig : BaseDefaultConfig
	{
		public override string Description => "Test config";

        // Index = scatter count (0..5); rounded profile, 3+ scatters about once per 125 spins.
        public override double[] ScatterCountWeights => new double[] { 1000, 580, 205, 15, 2, 1 };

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
	"A:4,B:4,C:4,D:6,E:6,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,2,1,0;B:2,2,1,0;C:2,2,1,0;D:2,2,1,0;E:2,2,1,0;F:2,2,1,0;G:2,2,1,0;H:2,2,1,0;I:2,2,1,0;J:2,2,1,0",
	"A:4,B:4,C:4,D:6,E:6,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,2,1,0;B:2,2,1,0;C:2,2,1,0;D:2,2,1,0;E:2,2,1,0;F:2,2,1,0;G:2,2,1,0;H:2,2,1,0;I:2,2,1,0;J:2,2,1,0",
	"A:4,B:4,C:4,D:6,E:6,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,2,1,0;B:2,2,1,0;C:2,2,1,0;D:2,2,1,0;E:2,2,1,0;F:2,2,1,0;G:2,2,1,0;H:2,2,1,0;I:2,2,1,0;J:2,2,1,0",
	"A:4,B:4,C:4,D:6,E:6,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,2,1,0;B:2,2,1,0;C:2,2,1,0;D:2,2,1,0;E:2,2,1,0;F:2,2,1,0;G:2,2,1,0;H:2,2,1,0;I:2,2,1,0;J:2,2,1,0",
	"A:4,B:4,C:4,D:6,E:6,F:3,G:3,H:3,I:3,J:3,W:0,O:0 | A:2,2,1,0;B:2,2,1,0;C:2,2,1,0;D:2,2,1,0;E:2,2,1,0;F:2,2,1,0;G:2,2,1,0;H:2,2,1,0;I:2,2,1,0;J:2,2,1,0",
		};




		public override bool ShuffleReelSequences => false;
	}
}
