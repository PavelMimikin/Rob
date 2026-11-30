using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsBoxShapeDataSerializer : ISerializer<BoxShapeData>
	{
		public void Put(BoxShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out BoxShapeData value)
		{
			value = default(BoxShapeData);
			return false;
		}
	}
}
