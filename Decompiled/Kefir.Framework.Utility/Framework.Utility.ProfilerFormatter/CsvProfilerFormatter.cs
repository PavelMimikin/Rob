using System.Buffers;
using Framework.Utility.AppInfo;
using Framework.Utility.ProfilerEvent;
using Framework.Utility.TimeFormatter;

namespace Framework.Utility.ProfilerFormatter;

public class CsvProfilerFormatter : IProfilerFormatter
{
	private readonly Framework.Utility.AppInfo.AppInfo _appInfo;

	private readonly ITimeFormatter _timeFormatter;

	public CsvProfilerFormatter(Framework.Utility.AppInfo.AppInfo appInfo, ITimeFormatter timeFormatter)
	{
	}

	public IMemoryOwner<byte> Format(Framework.Utility.AppInfo.AppInfo appInfo, IProfilerEvent profilerEvent)
	{
		return null;
	}
}
