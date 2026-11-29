using Framework.Utility.ProfilerEvent;

namespace Framework.Utility.ProfilerConsumer;

public interface IProfilerConsumer
{
	void Consume(IProfilerEvent profilerEvent);
}
