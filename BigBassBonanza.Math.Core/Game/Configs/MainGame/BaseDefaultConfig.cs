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
			{"Ax5", 200},
			{"Ax4", 20},
			{"Ax3", 5},
			{"Ax2", 0.5},

			{"Bx5", 100},
			{"Bx4", 15},
			{"Bx3", 3},

			{"Cx5", 50},
			{"Cx4", 10},
			{"Cx3", 2},

			{"Dx5", 50},
			{"Dx4", 10},
			{"Dx3", 2},

			{"Ex5", 20},
			{"Ex4", 5},
			{"Ex3", 1},

			{"Fx5", 10},
			{"Fx4", 2.5},
			{"Fx3", 0.5},

			{"Gx5", 10},
			{"Gx4", 2.5},
			{"Gx3", 0.5},

			{"Hx5", 10},
			{"Hx4", 2.5},
			{"Hx3", 0.5},

			{"Ix5", 10},
			{"Ix4", 2.5},
			{"Ix3", 0.5},

			{"Jx5", 10},
			{"Jx4", 2.5},
			{"Jx3", 0.5},

            {"Ox3", 0},
            {"Ox4", 0},
            {"Ox5", 0},

			{"AnticipationOx2", 0},
		};

		public override int[][] LineGeometry => new int[][]
		{
			new int[]{ 5, 6, 7, 8, 9 },
			new int[]{ 0, 1, 2, 3, 4 },
			new int[]{ 10, 11, 12, 13, 14 },
			new int[]{ 5, 1, 2, 3, 9 },
			new int[]{ 5, 11, 12, 13, 9 },
			new int[]{ 10, 6, 2, 8, 14 },
			new int[]{ 0, 6, 12, 8, 4 },
			new int[]{ 10, 11, 7, 3, 4 },
			new int[]{ 0, 1, 7, 13, 14 },
			new int[]{ 10, 6, 7, 8, 4 },
		};
	}
}
