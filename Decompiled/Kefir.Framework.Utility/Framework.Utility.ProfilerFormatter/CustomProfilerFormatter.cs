using System.Buffers;
using Framework.Utility.AppInfo;
using Framework.Utility.ProfilerEvent;
using Framework.Utility.TimeFormatter;

namespace Framework.Utility.ProfilerFormatter;

public class CustomProfilerFormatter : IProfilerFormatter
{
	private readonly string _format;

	private readonly ITimeFormatter _timeFormatter;

	public CustomProfilerFormatter(string format, ITimeFormatter timeFormatter)
	{
	}

	public IMemoryOwner<byte> Format(Framework.Utility.AppInfo.AppInfo appInfo, IProfilerEvent profilerEvent)
	{
		return null;
	}

	private string Replace(string format)
	{
		return null;
	}
}
