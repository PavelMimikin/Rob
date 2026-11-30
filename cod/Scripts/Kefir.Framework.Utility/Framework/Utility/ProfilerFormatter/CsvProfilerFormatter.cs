using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Utility.AppInfo;
using Framework.Utility.ProfilerEvent;
using Framework.Utility.TimeFormatter;

namespace Framework.Utility.ProfilerFormatter
{
	[NullableContext(1)]
	[Nullable(0)]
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
}
