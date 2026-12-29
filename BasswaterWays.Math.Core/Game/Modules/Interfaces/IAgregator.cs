using System.Collections.Generic;

namespace Assets.Scripts.Modules.Interfaces
{
    public interface IAgregator : IModule
    {
        void Add(IModule module, double weight = 1);
        IModule Get(string name, bool recursive = false);
        T Get<T>(string name, bool recursive = false) where T:IModule;
        T FindFirstOfType<T>(bool recursive = true) where T : IModule;

		IModule CurrentModule { get; }

        public IEnumerable<IModule> Modules { get; }

        public void GetAllLeafs(List<IModule> output);
		public IModule GetRandomLeaf();
	}
}
