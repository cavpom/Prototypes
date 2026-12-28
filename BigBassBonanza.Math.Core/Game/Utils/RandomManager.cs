using System;

namespace Assets.Scripts.Utils
{
	public static class RandomManager
	{
		public static int RandomSeed
		{
			get
			{
				int seed = Guid.NewGuid().GetHashCode() & int.MaxValue;
				return seed == 0 ? 1 : seed;
			}
		}

		public static IRandom Get()
		{
			return Get(RandomSeed);
		}

		public static IRandom Get(int seed)
		{
			return new SystemRandom(seed);
		}
	}
}
