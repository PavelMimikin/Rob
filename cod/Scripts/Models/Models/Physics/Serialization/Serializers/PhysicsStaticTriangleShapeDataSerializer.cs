using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.StaticShapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsStaticTriangleShapeDataSerializer : ISerializer<StaticTriangleShapeData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		public void Put(StaticTriangleShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out StaticTriangleShapeData value)
		{
			value = default(StaticTriangleShapeData);
			return false;
		}
	}
}
