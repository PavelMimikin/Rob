using System;
using Framework.Utility.ProfilerContext;

namespace Framework.Utility.Profiler;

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
