using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.StaticShapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsStaticBoxShapeDataSerializer : ISerializer<StaticBoxShapeData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		private readonly ISerializer<Quaternion> _quaternionSerializer;

		public void Put(StaticBoxShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out StaticBoxShapeData value)
		{
			value = default(StaticBoxShapeData);
			return false;
		}
	}
}
