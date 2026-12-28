
namespace Assets.Scripts.Configs.Abstract
{
	public class AbstractConfig
	{
		public virtual string Name => GetType().Name;
		public virtual string Description => null;

		public virtual int FieldWidth => 0;
		public virtual int FieldHeight => 0;
	}
}
