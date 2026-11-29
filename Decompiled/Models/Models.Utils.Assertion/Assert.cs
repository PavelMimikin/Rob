using System;
using System.Diagnostics;
using System.Numerics;
using Models.Physics.Utils;

namespace Models.Utils.Assertion;

public static class Assert
{
	[Conditional("DEVELOP")]
	public static void Condition(bool value)
	{
	}

	[Conditional("DEVELOP")]
	public static void Condition(bool value, string errorMessage)
	{
	}

	[Conditional("DEVELOP")]
	public static void FloatValidation(float value)
	{
	}

	[Conditional("DEVELOP")]
	public static void FloatValidation(float value, string errorMessage)
	{
	}

	[Conditional("DEVELOP")]
	public static void VectorValidation(in Vector3 v)
	{
	}

	[Conditional("DEVELOP")]
	public static void VectorValidation(in Vector3 v, string errorMessage)
	{
	}

	[Conditional("DEVELOP")]
	public static void DirectionValidation(in Vector3 v)
	{
	}

	[Conditional("DEVELOP")]
	public static void DirectionValidation(in Vector3 v, string errorMessage)
	{
	}

	[Conditional("DEVELOP")]
	public static void QuaternionValidation(in Quaternion q)
	{
	}

	[Conditional("DEVELOP")]
	public static void QuaternionValidation(in Quaternion q, string errorMessage)
	{
	}

	[Conditional("DEVELOP")]
	public static void OrientationValidation(in Quaternion q)
	{
	}

	[Conditional("DEVELOP")]
	public static void OrientationValidation(in Quaternion q, string errorMessage)
	{
	}

	[Conditional("DEVELOP")]
	public static void ManifoldValidation(in ReadOnlySpan<ManifoldPoint> manifolds, string errorMessage)
	{
	}

	[Conditional("DEVELOP")]
	public static void ManifoldPointValidation(in ManifoldPoint manifoldPoint, string errorMessage)
	{
	}
}
