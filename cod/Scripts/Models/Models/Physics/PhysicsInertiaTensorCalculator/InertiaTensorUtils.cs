using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.PhysicsInertiaTensorCalculator
{
	public static class InertiaTensorUtils
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CalculateLocalBoxInertiaTensorMatrix(float width, float height, float length, float mass, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CalculateInvertedLocalBoxInertiaTensorMatrix(float width, float height, float length, float mass, [In][IsReadOnly] ref Span<float> result)
		{
		}
	}
}
