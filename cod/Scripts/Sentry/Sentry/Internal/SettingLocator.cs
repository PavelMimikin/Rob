using System.Reflection;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class SettingLocator
	{
		[Nullable(1)]
		private readonly SentryOptions _options;

		public Assembly AssemblyForAttributes { get; protected set; }

		[NullableContext(1)]
		public SettingLocator(SentryOptions options)
		{
		}

		[NullableContext(1)]
		public virtual string GetEnvironmentVariable(string variable)
		{
			return null;
		}

		[NullableContext(1)]
		public string GetDsn()
		{
			return null;
		}

		[NullableContext(1)]
		public string GetEnvironment()
		{
			return null;
		}

		public string GetEnvironment(bool useDefaultIfNotFound)
		{
			return null;
		}

		public string GetRelease()
		{
			return null;
		}
	}
}
