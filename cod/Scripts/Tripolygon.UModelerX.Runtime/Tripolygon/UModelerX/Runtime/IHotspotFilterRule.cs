using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public interface IHotspotFilterRule
	{
		public enum Rotation
		{
			None = 0,
			Up = 1,
			Left = 2,
			Right = 4,
			Down = 8,
			All = 15
		}

		bool Filtered(AABB aabb, Vector3[] planePos, Vector2[] planeUV, int[] outlineIndices, PlaneEx plane, ref Rotation allowRotation, ref float priorty);

		Rotation GetRotation(PlaneEx plane);
	}
}
