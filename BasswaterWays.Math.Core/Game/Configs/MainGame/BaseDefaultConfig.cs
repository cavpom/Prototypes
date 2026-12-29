using Assets.Scripts.Configs.Abstract;
using System.Collections.Generic;

namespace Assets.Scripts.Configs.MainGame
{
	public class BaseDefaultConfig : BaseAbstractConfig
	{
		public const int MAX_WIN_CAP = 1500;

		public override int FieldWidth => 5;
		public override int FieldHeight => 3;
		public override string[] Symbols => new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "W", "O" };
		public override Dictionary<string, double> Combinations => new Dictionary<string, double>
		{
			{"Ax5", 40},
			{"Ax4", 10},
			{"Ax3", 2},
			{"Ax2", 0.1},

			{"Bx5", 25},
			{"Bx4", 5},
			{"Bx3", 1},

			{"Cx5", 15},
			{"Cx4", 2},
			{"Cx3", 0.5},

			{"Dx5", 15},
			{"Dx4", 2},
			{"Dx3", 0.5},

			{"Ex5", 5},
			{"Ex4", 1},
			{"Ex3", 0.2},

			{"Fx5", 2},
			{"Fx4", 0.5},
			{"Fx3", 0.1},

			{"Gx5", 2},
			{"Gx4", 0.5},
			{"Gx3", 0.1},

			{"Hx5", 2},
			{"Hx4", 0.5},
			{"Hx3", 0.1},

			{"Ix5", 2},
			{"Ix4", 0.5},
			{"Ix3", 0.1},

			{"Jx5", 2},
			{"Jx4", 0.5},
			{"Jx3", 0.1},


		};

	}
}
