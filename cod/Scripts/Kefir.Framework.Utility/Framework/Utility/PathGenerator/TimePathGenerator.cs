using System.Runtime.CompilerServices;
using Framework.Utility.TimeFormatter;

namespace Framework.Utility.PathGenerator
{
	[NullableContext(1)]
	[Nullable(0)]
	public class TimePathGenerator : IPathGenerator
	{
		private readonly string _format;

		private readonly ITimeFormatter _dateFormatter;

		private readonly ITimeFormatter _tsFormatter;

		public TimePathGenerator(string format, ITimeFormatter dateFormatter, ITimeFormatter tsFormatter)
		{
		}

		public string Generate()
		{
			return null;
		}

		private string Replace(string format)
		{
			return null;
		}
	}
}
