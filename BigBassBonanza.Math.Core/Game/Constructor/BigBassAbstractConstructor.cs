using Assets.Scripts.Configs.Abstract;
using Assets.Scripts.Modules;
using Assets.Scripts.Utils;
using System;

namespace Assets.Scripts.Constructor
{
    public class BigBassAbstractConstructor
    {
		public SlotModule module;
		protected AbstractConfig config;
		protected readonly IRandom random;

		public BigBassAbstractConstructor(AbstractConfig config, IRandom random)
        {
			Logger.Log($"Constructing {GetType().Name} with config: {config?.GetType().Name ?? "null"} and random: {random?.GetType().Name ?? "null"}");
			this.config = config ?? throw new ArgumentNullException(nameof(config));
			this.random = random ?? throw new ArgumentNullException(nameof(random));
			Construct();
		}

        protected virtual void Construct()
        {
        }
    }
}
