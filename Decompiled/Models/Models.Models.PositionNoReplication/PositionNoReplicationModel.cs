using System.Numerics;
using Models.Models.PositionModel;

namespace Models.Models.PositionNoReplication;

public class PositionNoReplicationModel : IPositionModel
{
	public float X { get; private set; }

	public float Y { get; private set; }

	public float Z { get; private set; }

	public Vector3 Value => default;

	public void Set(float x, float y, float z)
	{
	}

	public void Set(in Vector3 value)
	{
	}
}
