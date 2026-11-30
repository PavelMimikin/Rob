using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Utils.Sentry.TPSO
{
	public abstract class CrashCase
	{
		[CompilerGenerated]
		private readonly object _003CLocker_003Ek__BackingField;

		public abstract string Path { get; }

		public string FullPath
		{
			get
			{
				return null;
			}
		}

		public object Locker
		{
			[CompilerGenerated]
			get
			{
				return _003CLocker_003Ek__BackingField;
			}
		}

		public abstract Task Handle();

		public abstract void Clear();
	}
}
