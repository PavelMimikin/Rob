using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.StaticBodies.Data;
using Models.Physics.Types;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsStaticBodyDataSerializer : ISerializer<StaticBodyData>
	{
		private readonly ISerializer<StaticShapeType> _staticShapeTypeSerializer;

		public void Put(StaticBodyData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out StaticBodyData value)
		{
			value = default(StaticBodyData);
			return false;
		}
	}
}
