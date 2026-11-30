using System.Collections.Generic;
using OccaSoftware.MotionBlur.Runtime;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.TransparentMotionVectors
{
	public class TransparentMotionVectorsFeature : ScriptableRendererFeature
	{
		private TransparentDepthPostpassPass _depthPostPass;

		private TransparentMotionVectorsPass _motionVectorsPass;

		private List<MotionBlurRendererFeature> _motionBlurRendererFeatures;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}
	}
}
