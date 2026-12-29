namespace Assets.Scripts.Modules.Interfaces
{
    public interface IModule
    {
        string Name { get; }
        bool Enabled { get; set; }
        double RTP { get; }
        double Weight { get; set; }
        IAgregator Parent { get; set; }
        IMainModule Root { get; }
        void Initialize();
        void Calculate();
        void Spin();
    }
}
