using System.Numerics;

namespace Models.Models.PositionModel;

public class PositionModel : IPositionModel
{
	public float X { get; }

	public float Y { get; }

	public float Z { get; }

	public PositionModel(Vector3 position)
	{
	}

	public PositionModel(float x, float y, float z)
	{
	}
}
