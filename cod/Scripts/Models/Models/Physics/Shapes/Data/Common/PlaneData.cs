using References.Attributes;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Data.Common
{
	[BinarySerializable]
	public struct PlaneData
	{
		public float3 Normal;

		public float Distance;
	}
}
