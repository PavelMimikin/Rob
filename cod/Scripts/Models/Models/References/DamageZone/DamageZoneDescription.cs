using System;
using System.Runtime.CompilerServices;
using Models.References.Colliders;
using References.Attributes;

namespace Models.References.DamageZone
{
	[BinarySerializable]
	public class DamageZoneDescription
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<DamageZoneEffectDescription> _003CEffectFunc_003Ek__BackingField;

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public Func<DamageZoneEffectDescription> EffectFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectFunc_003Ek__BackingField;
			}
		}

		public DamageZoneEffectDescription Effect
		{
			get
			{
				return null;
			}
		}

		public DamageZoneDescription(CollidersDescription colliders, Func<DamageZoneEffectDescription> effectFunc)
		{
		}

		public static DamageZoneDescription New(CollidersDescription colliders, DamageZoneEffectDescription effect)
		{
			return null;
		}
	}
}
