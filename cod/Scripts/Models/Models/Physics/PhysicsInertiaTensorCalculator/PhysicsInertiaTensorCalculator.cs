using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Types;

namespace Models.Physics.PhysicsInertiaTensorCalculator
{
	public class PhysicsInertiaTensorCalculator : IPhysicsInertiaTensorCalculator
	{
		private readonly float[] _totalInertiaTensorMatrix;

		public void InitializeNewCalculation()
		{
		}

		public void AddShape(PhysicsShapesData data, ShapeType type, int id, [In][IsReadOnly] ref Vector3 translation, [In][IsReadOnly] ref Quaternion rotation)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void GetResult(float density, [In][IsReadOnly] ref Span<float> result)
		{
		}

		public void GetInvertedResult(float density, [In][IsReadOnly] ref Span<float> result)
		{
		}

		private void GetLocalShapeInertiaTensorMatrix(PhysicsShapesData data, ShapeType type, int id, float volume, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void GetLocalBoxInertiaTensorMatrix([In][IsReadOnly] ref BoxShapeData data, float volume, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void GetLocalRoundedBoxInertiaTensorMatrix([In][IsReadOnly] ref RoundedBoxShapeData data, float volume, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void GetLocalHullInertiaTensorMatrix([In][IsReadOnly] ref RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, float volume, [In][IsReadOnly] ref Span<float> result)
		{
		}

		void IPhysicsInertiaTensorCalculator.AddShape(PhysicsShapesData data, ShapeType type, int id, [In][IsReadOnly] ref Vector3 translation, [In][IsReadOnly] ref Quaternion rotation)
		{
		}

		void IPhysicsInertiaTensorCalculator.GetResult(float density, [In][IsReadOnly] ref Span<float> result)
		{
		}

		void IPhysicsInertiaTensorCalculator.GetInvertedResult(float density, [In][IsReadOnly] ref Span<float> result)
		{
		}
	}
}
