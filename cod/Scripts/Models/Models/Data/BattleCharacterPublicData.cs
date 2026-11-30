using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Vehicle;
using Models.References.Weapon;

namespace Models.Data
{
	public class BattleCharacterPublicData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CShotPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CShotDirection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<WeaponDescription> _003CShotWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasArmor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleTypeDescription> _003CVehicleType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte> _003CMeleeAttackSurfaceHit_003Ek__BackingField;

		public IPrimitiveData<Vector3> ShotPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CShotPosition_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector3> ShotDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CShotDirection_003Ek__BackingField;
			}
		}

		public IPrimitiveData<WeaponDescription> ShotWeapon
		{
			[CompilerGenerated]
			get
			{
				return _003CShotWeapon_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasArmor
		{
			[CompilerGenerated]
			get
			{
				return _003CHasArmor_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleTypeDescription> VehicleType
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte> MeleeAttackSurfaceHit
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackSurfaceHit_003Ek__BackingField;
			}
		}
	}
}
