using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data;
using Models.Physics.Types;

namespace Models.Physics.PhysicsInertiaTensorCalculator
{
	public interface IPhysicsInertiaTensorCalculator
	{
		void InitializeNewCalculation();

		void AddShape(PhysicsShapesData data, ShapeType type, int id, [In][IsReadOnly] ref Vector3 translation, [In][IsReadOnly] ref Quaternion rotation);

		void GetResult(float density, [In][IsReadOnly] ref Span<float> result);

		void GetInvertedResult(float density, [In][IsReadOnly] ref Span<float> result);
	}
}
