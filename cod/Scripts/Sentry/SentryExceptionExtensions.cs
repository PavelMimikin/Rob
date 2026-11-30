using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

[NullableContext(1)]
[Nullable(0)]
[EditorBrowsable(EditorBrowsableState.Never)]
public static class SentryExceptionExtensions
{
	public static void AddSentryTag(this Exception ex, string name, string value)
	{
	}

	public static void AddSentryContext(this Exception ex, string name, IReadOnlyDictionary<string, object> data)
	{
	}

	public static void SetSentryMechanism(this Exception ex, string type, [Nullable(2)] string description = null, bool? handled = null, bool? terminal = null)
	{
	}
}
