using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.StaticShapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsStaticCapsuleShapeDataSerializer : ISerializer<StaticCapsuleShapeData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		private readonly ISerializer<Quaternion> _quaternionSerializer;

		public void Put(StaticCapsuleShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out StaticCapsuleShapeData value)
		{
			value = default(StaticCapsuleShapeData);
			return false;
		}
	}
}
