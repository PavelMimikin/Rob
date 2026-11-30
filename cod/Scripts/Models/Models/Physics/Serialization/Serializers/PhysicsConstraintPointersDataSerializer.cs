using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Constraints.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsConstraintPointersDataSerializer : ISerializer<ConstraintPointersData>
	{
		public void Put(ConstraintPointersData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out ConstraintPointersData value)
		{
			value = default(ConstraintPointersData);
			return false;
		}
	}
}
