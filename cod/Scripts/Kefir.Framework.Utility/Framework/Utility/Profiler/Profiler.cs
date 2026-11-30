using System;
using System.Runtime.CompilerServices;
using Framework.Utility.ProfilerContext;

namespace Framework.Utility.Profiler
{
	[NullableContext(1)]
	[Nullable(0)]
	public class Profiler : IProfiler
	{
		private readonly Framework.Utility.ProfilerContext.ProfilerContext _context;

		private readonly string _source;

		public Profiler(Framework.Utility.ProfilerContext.ProfilerContext context, string source)
		{
		}

		public IDisposable Start(string label)
		{
			return null;
		}
	}
}
