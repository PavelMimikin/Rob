using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Utility.AppInfo;
using Framework.Utility.ProfilerEvent;

namespace Framework.Utility.ProfilerFormatter
{
	[NullableContext(1)]
	public interface IProfilerFormatter
	{
		IMemoryOwner<byte> Format(Framework.Utility.AppInfo.AppInfo appInfo, IProfilerEvent profilerEvent);
	}
}
