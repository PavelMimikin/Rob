using System.Numerics;
using Models.Models.PositionModel;

namespace Models.Models.KinematicObjectTransform;

public class KinematicObjectTransformModel : IPositionModel
{
	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public Vector3 Position { get; set; }

	public Quaternion Orientation { get; set; }
}
