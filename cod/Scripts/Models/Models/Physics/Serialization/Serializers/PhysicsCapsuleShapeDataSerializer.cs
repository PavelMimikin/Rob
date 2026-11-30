using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsCapsuleShapeDataSerializer : ISerializer<CapsuleShapeData>
	{
		public void Put(CapsuleShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out CapsuleShapeData value)
		{
			value = default(CapsuleShapeData);
			return false;
		}
	}
}
