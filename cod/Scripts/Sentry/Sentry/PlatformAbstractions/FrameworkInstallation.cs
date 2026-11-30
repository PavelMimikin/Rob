using System;
using System.Runtime.CompilerServices;

namespace Sentry.PlatformAbstractions
{
	[NullableContext(2)]
	[Nullable(0)]
	public class FrameworkInstallation
	{
		public string ShortName { get; set; }

		public Version Version { get; set; }

		public int? ServicePack { get; set; }

		public FrameworkProfile? Profile { get; set; }

		public int? Release { get; set; }

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}
	}
}
