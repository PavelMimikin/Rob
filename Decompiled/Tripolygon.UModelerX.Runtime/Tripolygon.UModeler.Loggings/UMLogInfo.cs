using System;
using System.Diagnostics;

namespace Tripolygon.UModeler.Loggings;

public struct UMLogInfo
{
	public UMLogLevel LogLevel { get; set; }

	public StackTrace StackTrace { get; set; }

	public string FileName { get; set; }

	public int LineNumber { get; set; }

	public string[] Tags { get; set; }

	public object Message { get; set; }

	public Exception Exception { get; set; }

	public DateTime DateTime { get; set; }
}
