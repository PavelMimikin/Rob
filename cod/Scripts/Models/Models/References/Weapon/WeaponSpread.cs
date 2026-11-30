using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponSpread
	{
		[CompilerGenerated]
		private readonly WeaponStateSpread _003CMovingStand_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponStateSpread _003CMovingCrouch_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponStateSpread _003CStillStand_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponStateSpread _003CStillCrouch_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponStateSpread _003CAimed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponStateSpread _003CInAir_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CShotInc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTickDec_003Ek__BackingField;

		public WeaponStateSpread MovingStand
		{
			[CompilerGenerated]
			get
			{
				return _003CMovingStand_003Ek__BackingField;
			}
		}

		public WeaponStateSpread MovingCrouch
		{
			[CompilerGenerated]
			get
			{
				return _003CMovingCrouch_003Ek__BackingField;
			}
		}

		public WeaponStateSpread StillStand
		{
			[CompilerGenerated]
			get
			{
				return _003CStillStand_003Ek__BackingField;
			}
		}

		public WeaponStateSpread StillCrouch
		{
			[CompilerGenerated]
			get
			{
				return _003CStillCrouch_003Ek__BackingField;
			}
		}

		public WeaponStateSpread Aimed
		{
			[CompilerGenerated]
			get
			{
				return _003CAimed_003Ek__BackingField;
			}
		}

		public WeaponStateSpread InAir
		{
			[CompilerGenerated]
			get
			{
				return _003CInAir_003Ek__BackingField;
			}
		}

		public float ShotInc
		{
			[CompilerGenerated]
			get
			{
				return _003CShotInc_003Ek__BackingField;
			}
		}

		public float TickDec
		{
			[CompilerGenerated]
			get
			{
				return _003CTickDec_003Ek__BackingField;
			}
		}

		public WeaponSpread(WeaponStateSpread movingStand, WeaponStateSpread movingCrouch, WeaponStateSpread stillStand, WeaponStateSpread stillCrouch, WeaponStateSpread inAir, float shotInc, float tickDec, WeaponStateSpread aimed)
		{
		}
	}
}
