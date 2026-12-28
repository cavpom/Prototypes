namespace Assets.Scripts.Simulator.Stats
{
	public class RoundInfo
	{
		public double Winning;

		public virtual void Reset()
		{
			Winning = 0;
		}
	}
}
