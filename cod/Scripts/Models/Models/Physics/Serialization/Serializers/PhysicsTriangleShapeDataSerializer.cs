using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsTriangleShapeDataSerializer : ISerializer<TriangleShapeData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		public void Put(TriangleShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out TriangleShapeData value)
		{
			value = default(TriangleShapeData);
			return false;
		}
	}
}
