using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Types;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsStaticShapeTypeSerializer : ISerializer<StaticShapeType>
	{
		public void Put(StaticShapeType value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out StaticShapeType value)
		{
			value = default(StaticShapeType);
			return false;
		}
	}
}
