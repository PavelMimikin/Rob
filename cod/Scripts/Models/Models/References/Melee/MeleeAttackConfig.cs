using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Melee
{
	[BinarySerializable]
	public class MeleeAttackConfig
	{
		[CompilerGenerated]
		private readonly long _003CAttackTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCooldownTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDamageHead_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRange_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSqrRange_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCastHeightStand_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCastHeightCrouch_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCastLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCastRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxTargetYawCos_003Ek__BackingField;

		public long AttackTime
		{
			[CompilerGenerated]
			get
			{
				return _003CAttackTime_003Ek__BackingField;
			}
		}

		public long CooldownTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldownTime_003Ek__BackingField;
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

		public int DamageHead
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageHead_003Ek__BackingField;
			}
		}

		public float Range
		{
			[CompilerGenerated]
			get
			{
				return _003CRange_003Ek__BackingField;
			}
		}

		public float SqrRange
		{
			[CompilerGenerated]
			get
			{
				return _003CSqrRange_003Ek__BackingField;
			}
		}

		public float CastHeightStand
		{
			[CompilerGenerated]
			get
			{
				return _003CCastHeightStand_003Ek__BackingField;
			}
		}

		public float CastHeightCrouch
		{
			[CompilerGenerated]
			get
			{
				return _003CCastHeightCrouch_003Ek__BackingField;
			}
		}

		public float CastLength
		{
			[CompilerGenerated]
			get
			{
				return _003CCastLength_003Ek__BackingField;
			}
		}

		public float CastRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CCastRadius_003Ek__BackingField;
			}
		}

		public float MaxTargetYawCos
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxTargetYawCos_003Ek__BackingField;
			}
		}

		public MeleeAttackConfig(long attackTime, long cooldownTime, int damage, int damageHead, float castHeightStand, float castHeightCrouch, float castLength, float castRadius, float maxTargetYawCos)
		{
		}
	}
}
