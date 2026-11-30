using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.RegularGrid.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsRegularGridItemDataSerializer : ISerializer<PhysicsRegularGridItemData>
	{
		public void Put(PhysicsRegularGridItemData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsRegularGridItemData value)
		{
			value = default(PhysicsRegularGridItemData);
			return false;
		}
	}
}
