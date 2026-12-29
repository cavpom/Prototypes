using Assets.Scripts.Modules;
using Assets.Scripts.Modules.Interfaces;
using Assets.Scripts.Simulator.Stats;

namespace Assets.Scripts.Simulator.Executors
{
	public class Executor
	{
		public IModule Module;
		public RoundInfo roundInfo;
		public Executor(IModule module, RoundInfo roundInfo)
		{
			this.Module = module;
			this.roundInfo = roundInfo;
			Init();
		}

		public virtual void Init()
		{

		}

		public virtual void PrepareSpin()
		{

		}

		public virtual void Spin()
		{

		}
	}
}
