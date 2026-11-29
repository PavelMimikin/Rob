using System.Numerics;

namespace Models.Models.PositionModel;

public class OffsetPositionModel : IPositionModel
{
	private readonly IPositionModel _positionModel;

	private readonly Vector3 _offset;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public OffsetPositionModel(IPositionModel positionModel, Vector3 offset)
	{
	}
}
