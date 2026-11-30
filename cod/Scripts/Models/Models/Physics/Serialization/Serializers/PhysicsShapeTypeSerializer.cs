using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Types;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsShapeTypeSerializer : ISerializer<ShapeType>
	{
		public void Put(ShapeType value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out ShapeType value)
		{
			value = default(ShapeType);
			return false;
		}
	}
}
