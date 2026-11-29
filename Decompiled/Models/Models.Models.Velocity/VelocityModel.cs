using System.Numerics;
using Framework.Replication.Data.Primitive;

namespace Models.Models.Velocity;

public class VelocityModel
{
	private const float _movingEps = 1E-05f;

	private readonly IPrimitiveData<Vector3> _data;

	public Vector3 Value => default;

	public bool IsMoving => false;

	public VelocityModel(IPrimitiveData<Vector3> data)
	{
	}

	public void Set(in Vector3 value, float eps)
	{
	}
}
