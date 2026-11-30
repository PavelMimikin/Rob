using Unity.Mathematics;

namespace Utils.Constraints.Data
{
	public struct ConstraintEntityData
	{
		public float3 Position;

		public quaternion Orientation;

		public bool PositionChanged;

		public bool OrientationChanged;
	}
}
