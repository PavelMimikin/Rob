using System;

namespace KdTree.Math;

[Serializable]
public class FloatMath : TypeMath<float>
{
	public override float MinValue => 0f;

	public override float MaxValue => 0f;

	public override float Zero => 0f;

	public override float NegativeInfinity => 0f;

	public override float PositiveInfinity => 0f;

	public override int Compare(float a, float b)
	{
		return 0;
	}

	public override bool AreEqual(float a, float b)
	{
		return false;
	}

	public override float Add(float a, float b)
	{
		return 0f;
	}

	public override float Subtract(float a, float b)
	{
		return 0f;
	}

	public override float Multiply(float a, float b)
	{
		return 0f;
	}

	public override float DistanceSquaredBetweenPoints(float[] a, float[] b)
	{
		return 0f;
	}
}
