using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Utils.Geometry
{
	[IsReadOnly]
	public struct OrientedBoundingRect
	{
		public readonly float2 Position;

		public readonly float2 HalfSize;

		public readonly float2 AxisX;

		public readonly float2 AxisY;

		public OrientedBoundingRect(float2 position, quaternion rotation, float2 halfSize)
		{
			Position = default(float2);
			HalfSize = default(float2);
			AxisX = default(float2);
			AxisY = default(float2);
		}

		public bool Intersects(float2 rectMin, float2 rectMax)
		{
			return false;
		}

		private bool OverlapOnAxis(float2 axis, ReadOnlySpan<float2> vertices1, ReadOnlySpan<float2> vertices2)
		{
			return false;
		}

		private float2 GetInterval(float2 axis, ReadOnlySpan<float2> vertex)
		{
			return default(float2);
		}

		private float4 GetBoundingRect()
		{
			return default(float4);
		}

		private void GetVertices(Span<float2> vertices)
		{
		}

		public void DrawUsingGizmos(float positionY = 0f, float sizeY = 1f)
		{
		}
	}
}
