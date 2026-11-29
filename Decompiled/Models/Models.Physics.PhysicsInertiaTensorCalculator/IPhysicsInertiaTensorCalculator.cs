using System;
using System.Numerics;
using Models.Physics.Shapes.Data;
using Models.Physics.Types;

namespace Models.Physics.PhysicsInertiaTensorCalculator;

public interface IPhysicsInertiaTensorCalculator
{
	void InitializeNewCalculation();

	void AddShape(PhysicsShapesData data, ShapeType type, int id, in Vector3 translation, in Quaternion rotation);

	void GetResult(float density, in Span<float> result);

	void GetInvertedResult(float density, in Span<float> result);
}
