using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Types;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsBodyIdTypeSerializer : ISerializer<PhysicsBodyIdType>
	{
		public void Put(PhysicsBodyIdType value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsBodyIdType value)
		{
			value = default(PhysicsBodyIdType);
			return false;
		}
	}
}
