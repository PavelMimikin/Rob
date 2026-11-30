using System.Runtime.CompilerServices;
using Framework.Utility.ProfilerEvent;

namespace Framework.Utility.ProfilerConsumer
{
	[NullableContext(1)]
	public interface IProfilerConsumer
	{
		void Consume(IProfilerEvent profilerEvent);
	}
}
