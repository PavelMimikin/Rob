using System.Runtime.CompilerServices;
using Models.References.Colliders;
using References.Attributes;

namespace Models.References.Water
{
	[BinarySerializable]
	public class WaterZoneDescription
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSurfacePlaneDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsDecorative_003Ek__BackingField;

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public float SurfacePlaneDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CSurfacePlaneDistance_003Ek__BackingField;
			}
		}

		public bool IsDecorative
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDecorative_003Ek__BackingField;
			}
		}

		public WaterZoneDescription(CollidersDescription colliders, float surfacePlaneDistance, bool isDecorative)
		{
		}
	}
}
