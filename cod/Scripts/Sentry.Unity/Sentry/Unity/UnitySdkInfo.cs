using System.Runtime.CompilerServices;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class UnitySdkInfo
	{
		[CompilerGenerated]
		private static readonly string _003CVersion_003Ek__BackingField;

		public const string Name = "sentry.dotnet.unity";

		public const string PackageName = "upm:sentry.unity";

		public static readonly SdkVersion Sdk;

		public static string Version
		{
			[CompilerGenerated]
			get
			{
				return _003CVersion_003Ek__BackingField;
			}
		}
	}
}
