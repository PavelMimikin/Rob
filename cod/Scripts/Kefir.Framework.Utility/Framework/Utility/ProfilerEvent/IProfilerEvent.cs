using System.Runtime.CompilerServices;

namespace Framework.Utility.ProfilerEvent
{
	[NullableContext(1)]
	public interface IProfilerEvent
	{
		string Source { get; }

		string Label { get; }

		double ElapsedMilliseconds { get; }
	}
}
