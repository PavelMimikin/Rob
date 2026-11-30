using System;
using System.Runtime.CompilerServices;

namespace Framework.Utility.Profiler
{
	[NullableContext(1)]
	public interface IProfiler
	{
		IDisposable Start(string label);
	}
}
