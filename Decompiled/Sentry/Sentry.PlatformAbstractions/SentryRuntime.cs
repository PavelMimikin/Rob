using System;

namespace Sentry.PlatformAbstractions;

public class SentryRuntime : IEquatable<SentryRuntime>
{
	private static Lazy<SentryRuntime> _currentRuntime;

	public static SentryRuntime Current => null;

	public string? Name { get; }

	public string? Version { get; }

	public string? Raw { get; }

	public string? Identifier { get; }

	public SentryRuntime(string? name = null, string? version = null, string? raw = null, string? identifier = null)
	{
	}

	public override string? ToString()
	{
		return null;
	}

	public bool Equals(SentryRuntime? other)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
