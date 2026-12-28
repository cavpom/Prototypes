using Assets.Scripts.Modules.Interfaces;

namespace Assets.Scripts.Modules
{
    public class SlotModule : IModule
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public bool Enabled { get; set; }
        public double RTP { get; protected set; }

        public double Weight { get; set; }
        public IAgregator Parent { get; set; }
        public IMainModule Root
        {
            get
            {
                IAgregator current = Parent;
                while (current.Parent != null)
                {
                    current = current.Parent;
                }
                return (IMainModule)current;
            }
        }

        public SlotModule(string name, string description = null)
        {
            Name = name;
            Description = description;
            Enabled = true;
        }

        public virtual void Initialize()
        {
        }

        public virtual void Calculate()
        {
        }

        public virtual void Spin()
        {
        }
    }
}
