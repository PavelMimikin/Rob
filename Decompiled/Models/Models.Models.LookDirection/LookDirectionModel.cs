using System.Numerics;

namespace Models.Models.LookDirection;

public class LookDirectionModel
{
	private Vector3 _value;

	private float _yaw;

	private float _pitch;

	public Vector3 Value => default;

	public float Yaw => 0f;

	public float Pitch => 0f;

	public void Set(in Vector3 value, float yaw, float pitch)
	{
	}
}
