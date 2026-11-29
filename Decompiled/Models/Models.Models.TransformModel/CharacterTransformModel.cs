using System.Numerics;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Models.Models.TransformModel;

public class CharacterTransformModel : ITransformModel, IPositionModel, IRotationModel
{
	public float X { get; private set; }

	public float Y { get; private set; }

	public float Z { get; private set; }

	public float Rx => 0f;

	public float Ry => 0f;

	public float Rz => 0f;

	public float Pitch { get; set; }

	public float Yaw { get; set; }

	public float Roll { get; set; }

	public void SetPosition(float x, float y, float z)
	{
	}

	public void SetPosition(in Vector3 position)
	{
	}

	public override string ToString()
	{
		return null;
	}

	void ITransformModel.SetPosition(in Vector3 position)
	{
	}
}
