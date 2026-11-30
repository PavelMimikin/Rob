using System;

namespace UnityEngine.Rendering.Universal
{
	internal static class PlatformAutoDetect
	{
		private sealed class PlatformDetectionCache
		{
			public readonly bool isXRMobile;

			public readonly bool isShaderAPIMobileDefined;

			public readonly bool isSwitch;

			public readonly bool isSwitch2;

			public readonly bool isRunningOnPowerVRGPU;
		}

		private static readonly Lazy<PlatformDetectionCache> platformCache;

		internal static bool isXRMobile
		{
			get
			{
				return false;
			}
		}

		internal static bool isShaderAPIMobileDefined
		{
			get
			{
				return false;
			}
		}

		internal static bool isSwitch
		{
			get
			{
				return false;
			}
		}

		internal static bool isSwitch2
		{
			get
			{
				return false;
			}
		}

		internal static bool isRunningOnPowerVRGPU
		{
			get
			{
				return false;
			}
		}

		internal static void Initialize()
		{
		}

		internal static ShEvalMode ShAutoDetect(ShEvalMode mode)
		{
			return ShEvalMode.Auto;
		}
	}
}
