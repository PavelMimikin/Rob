using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsBodyIdSerializer : ISerializer<PhysicsBodyId>
	{
		private readonly PhysicsBodyIdTypeSerializer _bodyIdTypeSerializer;

		public void Put(PhysicsBodyId value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsBodyId value)
		{
			value = default(PhysicsBodyId);
			return false;
		}
	}
}
