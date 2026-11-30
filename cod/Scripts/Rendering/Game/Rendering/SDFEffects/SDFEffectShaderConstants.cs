namespace Game.Rendering.SDFEffects
{
	public static class SDFEffectShaderConstants
	{
		public const string ClearEmitterGridKernel = "ClearEmitterGrid";

		public const string BuildEmitterGridKernel = "BuildEmitterGrid";

		public static readonly int EmitterSDFs;

		public static readonly int EmitterCellCounts;

		public static readonly int EmitterCellCountsRW;

		public static readonly int EmitterCellSdfIndices;

		public static readonly int EmitterCellSdfIndicesRW;

		public static readonly int EmitterGridOriginWS;

		public static readonly int EmitterSdfCount;

		public static readonly int EmitterCellSdfStride;
	}
}
