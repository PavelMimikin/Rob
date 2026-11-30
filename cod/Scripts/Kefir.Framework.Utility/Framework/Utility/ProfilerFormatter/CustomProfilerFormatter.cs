using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Utility.AppInfo;
using Framework.Utility.ProfilerEvent;
using Framework.Utility.TimeFormatter;

namespace Framework.Utility.ProfilerFormatter
{
	[NullableContext(1)]
	[Nullable(0)]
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
}
