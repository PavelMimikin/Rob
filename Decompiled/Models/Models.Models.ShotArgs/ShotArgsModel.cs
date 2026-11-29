using System.Numerics;
using Framework.Replication.Data.Primitive;
using Models.References.Weapon;

namespace Models.Models.ShotArgs;

public class ShotArgsModel
{
	private readonly IPrimitiveData<Vector3> _position;

	private readonly IPrimitiveData<Vector3> _direction;

	private readonly IPrimitiveData<WeaponDescription> _weapon;

	public Vector3 Position => default;

	public Vector3 Direction => default;

	public WeaponDescription Weapon => null;

	public float ShotStartOffsetFromCamera { get; private set; }

	public ShotArgsModel(IPrimitiveData<Vector3> position, IPrimitiveData<Vector3> direction, IPrimitiveData<WeaponDescription> weapon)
	{
	}

	public void Set(in Vector3 position, in Vector3 direction, WeaponDescription weapon, float shotStartOffsetFromCamera)
	{
	}
}
