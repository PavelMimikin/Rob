using System;
using System.Diagnostics;
using Framework.Utility.ProfilerConsumer;

namespace Framework.Utility.ProfilerEvent;

public class ProfilerEvent : IProfilerEvent, IDisposable
{
	private readonly IProfilerConsumer _consumer;

	private readonly Stopwatch _stopwatch;

	public string Source { get; }

	public string Label { get; }

	public double ElapsedMilliseconds => 0.0;

	public ProfilerEvent(IProfilerConsumer consumer, string source, string label)
	{
	}

	public void Dispose()
	{
	}
}
