using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Types;

namespace Models.Physics.PhysicsInertiaTensorCalculator;

public class PhysicsInertiaTensorCalculator : IPhysicsInertiaTensorCalculator
{
	private readonly float[] _totalInertiaTensorMatrix;

	public void InitializeNewCalculation()
	{
	}

	public void AddShape(PhysicsShapesData data, ShapeType type, int id, in Vector3 translation, in Quaternion rotation)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void GetResult(float density, in Span<float> result)
	{
	}

	public void GetInvertedResult(float density, in Span<float> result)
	{
	}

	private void GetLocalShapeInertiaTensorMatrix(PhysicsShapesData data, ShapeType type, int id, float volume, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void GetLocalBoxInertiaTensorMatrix(in BoxShapeData data, float volume, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void GetLocalRoundedBoxInertiaTensorMatrix(in RoundedBoxShapeData data, float volume, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void GetLocalHullInertiaTensorMatrix(in RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, float volume, in Span<float> result)
	{
	}

	void IPhysicsInertiaTensorCalculator.AddShape(PhysicsShapesData data, ShapeType type, int id, in Vector3 translation, in Quaternion rotation)
	{
	}

	void IPhysicsInertiaTensorCalculator.GetResult(float density, in Span<float> result)
	{
	}

	void IPhysicsInertiaTensorCalculator.GetInvertedResult(float density, in Span<float> result)
	{
	}
}
