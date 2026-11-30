using UnityEngine.Rendering;

namespace Game.Rendering.WaterEffects
{
	public static class WaterEffectsShaderConstants
	{
		public const string ClearSimulationKernel = "ClearSimulation";

		public const string RunSimulationKernel = "RunSimulation";

		public const string CalculateNormalsKernel = "CalculateNormals";

		public static readonly int StateToClear;

		public static readonly int Dispersion;

		public static readonly int EmitOneShotEmitters;

		public static readonly int PreviousState;

		public static readonly int CurrentState;

		public static readonly int ResultState;

		public static readonly int SimulationOffsetWS;

		public static readonly int SimulationScaleWS;

		public static readonly int PreviousStateOffsetWS;

		public static readonly int CurrentStateOffsetWS;

		public static readonly int NormalHeight;

		public static readonly int ResultNormal;

		public static readonly int SimulationResolution;

		public static readonly int WaterSurfacePositionWSY;

		public static readonly int SimulatedWater;

		public static readonly int SimulatedWaterNormal;

		public static readonly int SimulatedWaterOffsetWS;

		public static readonly int SimulatedWaterScaleWS;

		public static readonly GlobalKeyword SimulatedWaterEnabled;

		public static readonly int SimulatedWaterIsOcean;
	}
}
