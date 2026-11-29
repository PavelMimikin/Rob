using System;

namespace UnityEngine.Rendering.Universal;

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

	internal static bool isXRMobile => false;

	internal static bool isShaderAPIMobileDefined => false;

	internal static bool isSwitch => false;

	internal static bool isSwitch2 => false;

	internal static bool isRunningOnPowerVRGPU => false;

	internal static void Initialize()
	{
	}

	internal static ShEvalMode ShAutoDetect(ShEvalMode mode)
	{
		return ShEvalMode.Auto;
	}
}
