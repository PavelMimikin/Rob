using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.RegularGrid.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsRegularGridNodeDataSerializer : ISerializer<PhysicsRegularGridNodeData>
	{
		public void Put(PhysicsRegularGridNodeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsRegularGridNodeData value)
		{
			value = default(PhysicsRegularGridNodeData);
			return false;
		}
	}
}
