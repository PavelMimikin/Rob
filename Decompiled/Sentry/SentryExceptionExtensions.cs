using System;
using System.Collections.Generic;
using System.ComponentModel;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SentryExceptionExtensions
{
	public static void AddSentryTag(this Exception ex, string name, string value)
	{
	}

	public static void AddSentryContext(this Exception ex, string name, IReadOnlyDictionary<string, object> data)
	{
	}

	public static void SetSentryMechanism(this Exception ex, string type, string? description = null, bool? handled = null, bool? terminal = null)
	{
	}
}
