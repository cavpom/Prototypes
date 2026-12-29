using Assets.Scripts.Configs.MainGame;
using Assets.Scripts.Modules;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Constructor
{
    public class ModulesConstructor
    {
        private readonly int seed;
        public MainModule MainModule { get; private set; }

        public ModulesConstructor(int? seed = null)
        {
            this.seed = seed ?? RandomManager.RandomSeed;
        }

        public void Construct()
        {
            MainModule = new MainModule(RandomManager.Get(seed));
            var baseModules = new Agregator(MainModule.BASE, MainModule.Random);
            baseModules.Add(new BigBassBaseConstructor(new BaseTestConfig(), MainModule.Random).module);
            MainModule.Add(baseModules);
            MainModule.Initialize();
            MainModule.Calculate();
        }
    }
}
