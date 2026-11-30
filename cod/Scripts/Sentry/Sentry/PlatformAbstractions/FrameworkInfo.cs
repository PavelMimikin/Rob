using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.PlatformAbstractions
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class FrameworkInfo
	{
		[CompilerGenerated]
		private static readonly IReadOnlyDictionary<int, string> _003CNetFxReleaseVersionMap_003Ek__BackingField;

		public static IReadOnlyDictionary<int, string> NetFxReleaseVersionMap
		{
			[CompilerGenerated]
			get
			{
				return _003CNetFxReleaseVersionMap_003Ek__BackingField;
			}
		}

		[NullableContext(2)]
		public static FrameworkInstallation GetLatest(int clr)
		{
			return null;
		}

		public static IEnumerable<FrameworkInstallation> GetInstallations()
		{
			return null;
		}
	}
}
