using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class SentryScreenshot
	{
		internal static int GetTargetResolution(ScreenshotQuality quality)
		{
			return 0;
		}

		public static Texture2D CreateNewScreenshotTexture2D(SentryUnityOptions options)
		{
			return null;
		}

		internal static Texture2D CreateNewScreenshotTexture2D(SentryUnityOptions options, int width, int height)
		{
			return null;
		}
	}
}
