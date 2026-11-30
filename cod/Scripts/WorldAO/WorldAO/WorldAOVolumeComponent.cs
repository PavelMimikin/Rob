using UnityEngine;
using UnityEngine.Rendering;

namespace WorldAO
{
	[VolumeComponentMenu("Kefir/WorldAO")]
	public class WorldAOVolumeComponent : VolumeComponent, IPostProcessComponent
	{
		[Header("First Gradient")]
		public ClampedFloatParameter Intensity;

		public ClampedFloatParameter Pow;

		public ClampedFloatParameter Offset;

		public ClampedFloatParameter SmoothLimitBlacks;

		[Header("Depth Camera Settings")]
		public ClampedFloatParameter MinWorldPositionY;

		public Vector3Parameter CameraPosition;

		public FloatParameter CameraOrthographicSize;

		public FloatParameter CameraOrthographicSizeForLodCalculation;

		public FloatParameter CameraFarClipPlane;

		[Header("Depth Texture Post Processing")]
		public ClampedFloatParameter LimitOccluderHeight;

		public ClampedIntParameter DilationPassesCount;

		public BoolParameter Downsampling;

		public ClampedIntParameter BlurPassesCount;

		[Header("Debug")]
		public BoolParameter Debug;

		public bool IsActive()
		{
			return false;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
