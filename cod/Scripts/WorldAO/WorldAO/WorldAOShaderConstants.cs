namespace WorldAO
{
	public static class WorldAOShaderConstants
	{
		public static readonly int WorldAOTopDownDepth;

		public static readonly int WorldAOParams;

		public static readonly int WorldAOParams2;

		public static readonly int WorldAODepthCameraParams;

		public static readonly int WorldAODepthCameraParams2;

		public static readonly int DilationParams;

		public static readonly int SourceSize;

		public static readonly int SSAOParams;

		public const int CombineAOPass = 0;

		public const int HorizontalBlurPass = 1;

		public const int VerticalBlurPass = 2;

		public const int DebugPass = 3;

		public const int FilterOccludersHeightPass = 4;

		public const int DilationPass = 5;

		public static readonly int WorldAOTwoSidesBlendEnabled;

		public static readonly int WorldAOTwoSidesPlanePosition;

		public static readonly int WorldAOTwoSidesPlaneNormal;

		public static readonly int WorldAOTwoSidesIntensity;
	}
}
