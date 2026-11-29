using System.Numerics;
using Framework.Replication.Data.Primitive;

namespace Models.Models.ReplicatedLookDirection;

public class ReplicatedLookDirectionModel
{
	private readonly IPrimitiveData<Vector3> _data;

	public Vector3 Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public ReplicatedLookDirectionModel(IPrimitiveData<Vector3> data)
	{
	}
}
