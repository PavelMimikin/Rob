namespace UnityEngine.Rendering.PostProcessing
{
	public static class ColorUtilities
	{
		private const float logC_cut = 0.011361f;

		private const float logC_a = 5.555556f;

		private const float logC_b = 0.047996f;

		private const float logC_c = 0.244161f;

		private const float logC_d = 0.386036f;

		private const float logC_e = 5.301883f;

		private const float logC_f = 0.092819f;

		public static float StandardIlluminantY(float x)
		{
			return 0f;
		}

		public static Vector3 CIExyToLMS(float x, float y)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 ComputeColorBalance(float temperature, float tint)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 ColorToLift(Vector4 color)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 ColorToInverseGamma(Vector4 color)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 ColorToGain(Vector4 color)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static float LogCToLinear(float x)
		{
			return 0f;
		}

		public static float LinearToLogC(float x)
		{
			return 0f;
		}

		public static uint ToHex(Color c)
		{
			return 0u;
		}

		public static Color ToRGBA(uint hex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}
	}
}
