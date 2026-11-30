using System.Runtime.CompilerServices;
using Framework.Core.Timer;

namespace Framework.Core.Timers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface ITimers
	{
		long Now { get; }

		ITimer StartTimer(long ts);
	}
}
