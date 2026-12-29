using Assets.Scripts.Modules.Interfaces;
using Assets.Scripts.Utils;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Modules
{
    public class Agregator : IModule, IAgregator
    {
        public string Name { get; protected set; }

        protected bool _enabled = true;
        public bool Enabled
        {
            get
            {
                return _enabled;
            }
            set
            {
                _enabled = value;
            }
        }

        protected double _rtp;
        public double RTP => _rtp;
        private List<IModule> _modules = new List<IModule>();

        public readonly IRandom Random;

		public virtual double Weight { get; set; } = 1.0;

        protected double _weightsSum;

        public IEnumerable<IModule> Modules => _modules;

        public IModule CurrentModule { get; protected set; }
        public IAgregator Parent { get; set; }
        public IMainModule Root
        {
            get
            {
                IAgregator current = this;
                while (current.Parent != null)
                {
                    current = current.Parent;
                }
                return (IMainModule)current;
            }
        }

        public Agregator(string name, IRandom random)
        {
            Name = name;
            this.Random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public virtual void Initialize()
        {
            if (_enabled)
            {
                foreach (var module in _modules)
                {
                    if (module.Enabled) module.Initialize();
                }
            }
        }

        public virtual void Calculate()
        {
            _weightsSum = 0.0;
            _rtp = 0.0;

            if (_enabled)
            {
                foreach (var module in _modules)
                {
                    if (module.Enabled)
                    {
                        module.Calculate();
                    }
                }

                _weightsSum = GetEnabledWeightsSum();

                foreach (var module in _modules)
                {
                    if (module.Enabled && module.Weight > 0.0)
                    {
                        _rtp += module.RTP * (module.Weight / _weightsSum);
                    }
                }
            }
        }

        public virtual void Add(IModule module, double weight = 1)
        {
            if (Get(module.Name) != null)
            {
                Logger.Error($"Module with name {module.Name} already exists in Agregator {Name}.");
            }
            module.Weight = weight;
			_modules.Add(module);
            module.Parent = this;

            if (CurrentModule == null) CurrentModule = module;
        }

        public virtual IModule Get(string name, bool recursive = false)
        {
			foreach (var module in _modules)
			{
				if (module.Name == name) return module;
				if (recursive && module is IAgregator agregator)
				{
					IModule nestedModule = agregator.Get(name, recursive);
					if (nestedModule != null) return nestedModule;
				}
			}
            return null;
		}

        public virtual IModule First()
        {
            return _modules.First();
        }

        public virtual T Get<T>(string name, bool recursive = false) where T : IModule
        {
            IModule module = Get(name, recursive);
			if (module != null && module is T)
			{
				return (T)module;
			}
            else
            {
                throw new System.Exception($"module {name} {module.GetType().Name} is not {typeof(T).Name}.");
            }
        }

		public virtual T FindFirstOfType<T>(bool recursive = true) where T : IModule
		{
			foreach (var module in _modules)
			{
				if (module is T) return (T)module;
				if (recursive && module is IAgregator agregator)
				{
					T result = agregator.FindFirstOfType<T>(recursive);
					if (result != null) return result;
				}
			}
			return default;
		}

		public void GetAllLeafs(List<IModule> output)
        {
            foreach (var module in _modules)
            {
                if (module.Enabled)
                {
                    if (module is IAgregator agregator) agregator.GetAllLeafs(output);
                    else output.Add(module);
                }
            }
        }

		public IModule GetRandomLeaf()
        {
            IModule module = GetRandomModule();
            if (module == null) return null;
            if (module is IAgregator agregator) return agregator.GetRandomLeaf();
            return module;
		}

		protected IModule GetRandomModule()
        {
            double weightsSum = GetEnabledWeightsSum();
            double value = Random.NextDouble() * weightsSum;
            IModule fallBack = null;
            foreach (var module in _modules)
            {
                if (module.Enabled)
                {
                    if (module.Weight <= 0.0) continue;
                    if (fallBack == null) fallBack = module;
					if (value < module.Weight)
					{
						return module;
					}
					value -= module.Weight;
				}
            }
            Logger.Error($"GetRandom() in Agregator {Name} somehow get out of range.");
            return fallBack;
        }

        private double GetEnabledWeightsSum()
        {
            double weightsSum = 0.0;
            foreach (var module in _modules)
            {
                if (!module.Enabled) continue;
                if (module.Weight < 0.0)
                {
                    throw new System.Exception($"Module {module.Name} in Agregator {Name} has negative weight {module.Weight}.");
                }
                weightsSum += module.Weight;
            }

            if (weightsSum <= 0.0)
            {
                throw new System.Exception($"Agregator {Name} enabled weights sum must be greater than zero.");
            }

            return weightsSum;
        }

        public virtual void Spin()
        {
            if (Enabled)
            {
                CurrentModule = GetRandomLeaf();
                CurrentModule.Spin();
            }
        }
    }
}
