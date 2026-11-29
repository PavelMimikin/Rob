using System.Buffers;
using Framework.Utility.AppInfo;
using Framework.Utility.ProfilerEvent;

namespace Framework.Utility.ProfilerFormatter;

public interface IProfilerFormatter
{
	IMemoryOwner<byte> Format(Framework.Utility.AppInfo.AppInfo appInfo, IProfilerEvent profilerEvent);
}
