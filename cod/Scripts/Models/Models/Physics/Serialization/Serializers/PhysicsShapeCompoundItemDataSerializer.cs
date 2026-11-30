using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data.Compound;
using Models.Physics.Types;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsShapeCompoundItemDataSerializer : ISerializer<PhysicsShapeCompoundItemData>
	{
		private readonly ISerializer<ShapeType> _shapeTypeSerializer;

		public void Put(PhysicsShapeCompoundItemData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsShapeCompoundItemData value)
		{
			value = default(PhysicsShapeCompoundItemData);
			return false;
		}
	}
}
