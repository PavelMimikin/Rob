using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Rendering.OutZones
{
	[VolumeComponentMenu("Kefir/OutZones")]
	public class OutZonesVolumeComponent : VolumeComponent, IPostProcessComponent
	{
		[Serializable]
		public sealed class MaterialParameter : VolumeParameter<Material>
		{
			public MaterialParameter(Material value, bool overrideState = false)
			{
			}
		}

		public MaterialParameter Material;

		public Vector2Parameter ZoneCenterXZ;

		public Vector2Parameter ZoneSizeXZ;

		public MinFloatParameter CullDistance;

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
