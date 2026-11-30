using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Core.Identified;
using Framework.Replication.Data.Primitive;

namespace Models.Utils.Extensions
{
	public static class PrimitiveDataExtensions
	{
		public static void TrySetValue(this IPrimitiveData<string> data, string value)
		{
		}

		public static void TrySetValue<T>(this IPrimitiveData<T> data, T value) where T : IEquatable<T>
		{
		}

		public static void TrySetValue<T>(this IPrimitiveData<T> data, IIdentified value) where T : class
		{
		}

		public static void TrySetValue(this IPrimitiveData<float> data, float value, float eps)
		{
		}

		public static void TrySetValue([TupleElementNames(new string[] { "x", "y", "z" })] this ValueTuple<IPrimitiveData<float>, IPrimitiveData<float>, IPrimitiveData<float>> data, [In][IsReadOnly] ref Vector3 value, float eps)
		{
		}

		public static void TrySetValue([TupleElementNames(new string[] { "x", "y", "z", "w" })] this ValueTuple<IPrimitiveData<float>, IPrimitiveData<float>, IPrimitiveData<float>, IPrimitiveData<float>> data, [In][IsReadOnly] ref Quaternion value, float eps)
		{
		}

		public static void TrySetValue(this IPrimitiveData<Vector2> data, [In][IsReadOnly] ref Vector2 value, float eps)
		{
		}

		public static void TrySetValue(this IPrimitiveData<Vector3> data, [In][IsReadOnly] ref Vector3 value, float eps)
		{
		}

		public static void TrySetValue(this IPrimitiveData<Vector4> data, [In][IsReadOnly] ref Vector4 value, float eps)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TrySetValue(this IPrimitiveData<Vector4> data, [In][IsReadOnly] ref Quaternion value, float eps)
		{
		}
	}
}
