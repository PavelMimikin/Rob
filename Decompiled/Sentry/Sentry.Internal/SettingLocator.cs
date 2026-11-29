using System.Reflection;

namespace Sentry.Internal;

internal class SettingLocator
{
	private readonly SentryOptions _options;

	public Assembly? AssemblyForAttributes { get; protected set; }

	public SettingLocator(SentryOptions options)
	{
	}

	public virtual string GetEnvironmentVariable(string variable)
	{
		return null;
	}

	public string GetDsn()
	{
		return null;
	}

	public string GetEnvironment()
	{
		return null;
	}

	public string? GetEnvironment(bool useDefaultIfNotFound)
	{
		return null;
	}

	public string? GetRelease()
	{
		return null;
	}
}
