using System;
using System.Runtime.CompilerServices;
using Unity.Collections;

namespace Utils.MeshTransformationTool;

internal struct Triangle : IEquatable<Triangle>
{
	public int index = 0;

	public int v0 = 0;

	public int v1 = 0;

	public int v2 = 0;

	public int subMeshIndex = 0;

	public int va0 = 0;

	public int va1 = 0;

	public int va2 = 0;

	public double err0 = 0.0;

	public double err1 = 0.0;

	public double err2 = 0.0;

	public double err3 = 0.0;

	public bool deleted = false;

	public bool dirty = false;

	public Vector3d n = default;

	public int this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Triangle(int index, int v0, int v1, int v2, int subMeshIndex)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void GetAttributeIndices(int[] attributeIndices)
	{
	}

	public void GetAttributeIndices(NativeArray<int> attributeIndices)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void GetErrors(double[] err)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void GetErrors(NativeArray<double> err)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(Triangle other)
	{
		return false;
	}
}
