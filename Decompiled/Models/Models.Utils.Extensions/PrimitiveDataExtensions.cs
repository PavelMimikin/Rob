using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Core.Identified;
using Framework.Replication.Data.Primitive;

namespace Models.Utils.Extensions;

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

	public static void TrySetValue(this (IPrimitiveData<float> x, IPrimitiveData<float> y, IPrimitiveData<float> z) data, in Vector3 value, float eps)
	{
	}

	public static void TrySetValue(this (IPrimitiveData<float> x, IPrimitiveData<float> y, IPrimitiveData<float> z, IPrimitiveData<float> w) data, in Quaternion value, float eps)
	{
	}

	public static void TrySetValue(this IPrimitiveData<Vector2> data, in Vector2 value, float eps)
	{
	}

	public static void TrySetValue(this IPrimitiveData<Vector3> data, in Vector3 value, float eps)
	{
	}

	public static void TrySetValue(this IPrimitiveData<Vector4> data, in Vector4 value, float eps)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void TrySetValue(this IPrimitiveData<Vector4> data, in Quaternion value, float eps)
	{
	}
}
