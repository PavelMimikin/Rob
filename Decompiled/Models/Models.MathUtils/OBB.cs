using System.Numerics;
using References.Attributes;

namespace Models.MathUtils;

[BinarySerializable]
public readonly struct OBB(Vector3 position, Vector3 halfSize, Quaternion rotation)
{
	public Vector3 Position { get; } = default;

	public Vector3 HalfSize { get; } = default;

	public Quaternion Rotation { get; } = default;

	public Vector3 AxisX { get; } = default;

	public Vector3 AxisY { get; } = default;

	public Vector3 AxisZ { get; } = default;

	public bool Contains(Vector3 point)
	{
		return false;
	}
}
