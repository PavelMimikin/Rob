namespace OccaSoftware.MotionBlur.Runtime
{
	internal static class Params
	{
		public const string KernelId = "ComputeMotionBlur";

		public static int _ScreenTexture;

		public static int _ScreenSizePx;

		public static int _DepthSeparationEnabled;

		public static int _DepthSeparationInverseDistance;

		public static int _VelocityScale;

		public static int _MaxSamples;

		public static int _FrameId;

		public static int _MotionBlurTarget;

		public static int os_MotionBlurMask;

		public static int _HasMask;

		public static int _InvertMask;

		public static int _StrictMask;

		public static int _MotionVectorTexture;
	}
}
