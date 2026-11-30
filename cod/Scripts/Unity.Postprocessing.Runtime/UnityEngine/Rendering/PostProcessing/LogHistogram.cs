namespace UnityEngine.Rendering.PostProcessing
{
	internal sealed class LogHistogram
	{
		public const int rangeMin = -9;

		public const int rangeMax = 9;

		private const int k_Bins = 128;

		public ComputeBuffer data { get; private set; }

		public void Generate(PostProcessRenderContext context)
		{
		}

		public Vector4 GetHistogramScaleOffsetRes(PostProcessRenderContext context)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector4);
		}

		public void Release()
		{
		}
	}
}
