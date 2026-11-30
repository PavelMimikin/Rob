using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.RegularGrid.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsRegularGridLinkDataSerializer : ISerializer<PhysicsRegularGridLinkData>
	{
		public void Put(PhysicsRegularGridLinkData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsRegularGridLinkData value)
		{
			value = default(PhysicsRegularGridLinkData);
			return false;
		}
	}
}
