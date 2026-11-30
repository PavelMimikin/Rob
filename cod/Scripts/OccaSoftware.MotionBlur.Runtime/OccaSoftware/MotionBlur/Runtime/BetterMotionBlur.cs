using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace OccaSoftware.MotionBlur.Runtime
{
	[Serializable]
	[VolumeComponentMenu("OccaSoftware/Better Motion Blur")]
	public sealed class BetterMotionBlur : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Set to On to enable Motion Blur processing.")]
		public ModeParameter mode;

		[Tooltip("Quality level used by the motion blur. Higher quality levels give better results but require more processing power.")]
		public QualityLevelParameter qualityLevel;

		[Tooltip("Simulated shutter speed. Affects the intensity of the motion blur effect. [units: seconds per frame]. For reference values, see: https://en.wikipedia.org/wiki/Shutter_speed.")]
		public FloatParameter shutterSpeed;

		[Tooltip("Enables Depth Separation. Depth Separation will force objects in the background to ignore foreground objects during blurring. This improves quality but has a performance cost.")]
		public ModeParameter depthSeparationMode;

		[Tooltip("The world-space distance for the maximum depth limit.")]
		public FloatParameter depthSeparationDistance;

		[Tooltip("When enabled, motion blur will not be applied to meshes in the layer mask.")]
		public ModeParameter maskMode;

		[Tooltip("When enabled, motion blur to other objects will exclude masked objects. When disabled, motion blur to other objects may include masked objects.")]
		public BoolParameter preferStrictMasks;

		[Tooltip("When enabled, motion blur will invert the mask, which will cause the layer mask to specify the layers to include in motion blur rendering.")]
		public BoolParameter invertMask;

		[Tooltip("Used to specify the layers to exclude from motion blur rendering.")]
		public LayerMaskParameter layerMask;

		private void OnValidate()
		{
		}

		public bool IsActive()
		{
			return false;
		}

		public bool IsTileCompatible()
		{
			return false;
		}

		public int QualityValue(QualityLevel qualityLevel)
		{
			return 0;
		}
	}
}
