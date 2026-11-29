namespace Framework.Utility.ProfilerEvent;

public interface IProfilerEvent
{
	string Source { get; }

	string Label { get; }

	double ElapsedMilliseconds { get; }
}
