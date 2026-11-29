using System.Numerics;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public readonly struct TripodDescription(float height, Vector3 shoulderOffset, float hand, float distance = 0f)
{
	public float Height { get; } = 0f;

	public Vector3 ShoulderOffset { get; } = default;

	public float Hand { get; } = 0f;

	public float Distance { get; } = 0f;

	public static TripodDescription Lerp(in TripodDescription from, in TripodDescription to, float t)
	{
		return default;
	}

	public Vector3 GetOffset(in Vector3 direction, bool isLeftShoulderView, out Vector3 handPosition)
	{
		handPosition = default;
		return default;
	}

	public Vector3 GetOffset(in Quaternion orientation, bool isLeftShoulderView, out Vector3 handPosition)
	{
		handPosition = default;
		return default;
	}

	public TripodDescription With(float distance)
	{
		return default;
	}
}
