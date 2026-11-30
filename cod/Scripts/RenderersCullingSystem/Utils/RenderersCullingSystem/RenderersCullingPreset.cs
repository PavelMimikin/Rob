using System;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	[Serializable]
	public class RenderersCullingPreset
	{
		public RenderersCullingMode Mode;

		public Vector2 CullDistanceStartEnd;

		public Vector2 CullSizeMinMax;

		[Range(0f, 1f)]
		public float CullScreenSize;

		public float CullScreenSizeMinDistanceOnGround;

		public float CullScreenSizeMinDistanceInAir;
	}
}
