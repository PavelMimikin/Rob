using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Utils;

namespace Models.Utils.Assertion
{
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
		public static void VectorValidation([In][IsReadOnly] ref Vector3 v)
		{
		}

		[Conditional("DEVELOP")]
		public static void VectorValidation([In][IsReadOnly] ref Vector3 v, string errorMessage)
		{
		}

		[Conditional("DEVELOP")]
		public static void DirectionValidation([In][IsReadOnly] ref Vector3 v)
		{
		}

		[Conditional("DEVELOP")]
		public static void DirectionValidation([In][IsReadOnly] ref Vector3 v, string errorMessage)
		{
		}

		[Conditional("DEVELOP")]
		public static void QuaternionValidation([In][IsReadOnly] ref Quaternion q)
		{
		}

		[Conditional("DEVELOP")]
		public static void QuaternionValidation([In][IsReadOnly] ref Quaternion q, string errorMessage)
		{
		}

		[Conditional("DEVELOP")]
		public static void OrientationValidation([In][IsReadOnly] ref Quaternion q)
		{
		}

		[Conditional("DEVELOP")]
		public static void OrientationValidation([In][IsReadOnly] ref Quaternion q, string errorMessage)
		{
		}

		[Conditional("DEVELOP")]
		public static void ManifoldValidation([In][IsReadOnly] ref ReadOnlySpan<ManifoldPoint> manifolds, string errorMessage)
		{
		}

		[Conditional("DEVELOP")]
		public static void ManifoldPointValidation([In][IsReadOnly] ref ManifoldPoint manifoldPoint, string errorMessage)
		{
		}
	}
}
