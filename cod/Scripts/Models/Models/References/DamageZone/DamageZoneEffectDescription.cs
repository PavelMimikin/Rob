using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DamageZone
{
	[BinarySerializable]
	public class DamageZoneEffectDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDamagePeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVelocityModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBlockSprint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBlockJump_003Ek__BackingField;

		public bool HasDamage
		{
			get
			{
				return false;
			}
		}

		public int Damage
		{
			[CompilerGenerated]
			get
			{
				return _003CDamage_003Ek__BackingField;
			}
		}

		public long DamagePeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CDamagePeriod_003Ek__BackingField;
			}
		}

		public bool HasVelocityModifier
		{
			get
			{
				return false;
			}
		}

		public float VelocityModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CVelocityModifier_003Ek__BackingField;
			}
		}

		public bool IsBlockSprint
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBlockSprint_003Ek__BackingField;
			}
		}

		public bool IsBlockJump
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBlockJump_003Ek__BackingField;
			}
		}

		public DamageZoneEffectDescription(string id, int index, int damage, long damagePeriod, float velocityModifier, bool isBlockSprint, bool isBlockJump)
			: base(null, 0)
		{
		}
	}
}
