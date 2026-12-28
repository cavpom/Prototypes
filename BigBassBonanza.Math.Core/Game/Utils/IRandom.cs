using System;

namespace Assets.Scripts.Utils
{
	public interface IRandom
	{
		int Seed { get; }
		void SetSeed(int seed);
		void RegenerateSeed();
		int NextInt(int max);
		int NextInt(int min, int max);
		double NextDouble();
	}

	public class SystemRandom : IRandom
	{
		private Random random;

		public int Seed { get; private set; }

		public SystemRandom(int seed)
		{
			SetSeed(seed);
		}

		public void SetSeed(int seed)
		{
			Seed = seed;
			random = new Random(Seed);
		}

		public void RegenerateSeed()
		{
			SetSeed(RandomManager.RandomSeed);
		}

		public int NextInt(int max)
		{
			return random.Next(max);
		}

		public int NextInt(int min, int max)
		{
			return random.Next(min, max);
		}

		public double NextDouble()
		{
			return random.NextDouble();
		}
	}

}
