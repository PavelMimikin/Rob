using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	public class MemoryTraceWriter : ITraceWriter
	{
		private readonly Queue<string> _traceMessages;

		private readonly object _lock;

		public TraceLevel LevelFilter { get; set; }

		public void Trace(TraceLevel level, string message, [Nullable(2)] Exception ex)
		{
		}

		public IEnumerable<string> GetTraceMessages()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
