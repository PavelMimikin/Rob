using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsRoundedBoxShapeDataSerializer : ISerializer<RoundedBoxShapeData>
	{
		public void Put(RoundedBoxShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out RoundedBoxShapeData value)
		{
			value = default(RoundedBoxShapeData);
			return false;
		}
	}
}
