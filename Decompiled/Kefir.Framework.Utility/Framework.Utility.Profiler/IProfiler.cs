using System;

namespace Framework.Utility.Profiler;

public interface IProfiler
{
	IDisposable Start(string label);
}
