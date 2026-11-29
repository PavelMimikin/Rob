using System.Numerics;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Vehicle;
using Models.References.Weapon;

namespace Models.Data;

public class BattleCharacterPublicData : CompositeData
{
	public IPrimitiveData<Vector3> ShotPosition { get; }

	public IPrimitiveData<Vector3> ShotDirection { get; }

	public IPrimitiveData<WeaponDescription> ShotWeapon { get; }

	public IPrimitiveData<bool> HasArmor { get; }

	public IPrimitiveData<VehicleTypeDescription> VehicleType { get; }

	public IPrimitiveData<byte> MeleeAttackSurfaceHit { get; }
}
