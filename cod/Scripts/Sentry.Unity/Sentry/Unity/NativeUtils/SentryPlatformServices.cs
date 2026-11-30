using System;
using System.Runtime.CompilerServices;

namespace Sentry.Unity.NativeUtils
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class SentryPlatformServices
	{
		[Nullable(2)]
		private static ISentryUnityInfo _unityInfo;

		public static ISentryUnityInfo UnityInfo
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public static Action<SentryUnityOptions> PlatformConfiguration
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public static void CollectMainThreadData()
		{
		}
	}
}
