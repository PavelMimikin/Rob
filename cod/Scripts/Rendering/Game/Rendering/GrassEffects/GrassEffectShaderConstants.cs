using UnityEngine.Rendering;

namespace Game.Rendering.GrassEffects
{
	public static class GrassEffectShaderConstants
	{
		public const string UpdateGridKernel = "UpdateGrassEffectGrid";

		public const string RasterizeSDFsKernel = "RasterizeGrassEffectSDFs";

		public static readonly int Grid;

		public static readonly int PreviousGrid;

		public static readonly int ResultGrid;

		public static readonly int GridOriginWS;

		public static readonly int PreviousGridOriginWS;

		public static readonly int DeltaTime;

		public static readonly int HistoryValid;

		public static readonly GlobalKeyword GridEnabled;

		public static readonly int EmitterBendStrength;
	}
}
