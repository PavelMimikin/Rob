using System.Threading.Tasks;

namespace Utils.Sentry.TPSO;

public abstract class CrashCase
{
	public abstract string Path { get; }

	public string FullPath => null;

	public object Locker { get; }

	public abstract Task Handle();

	public abstract void Clear();
}
