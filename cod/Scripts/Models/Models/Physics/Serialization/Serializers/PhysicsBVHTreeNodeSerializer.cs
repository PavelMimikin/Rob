using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.BVHTree;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsBVHTreeNodeSerializer : ISerializer<BVHTreeNode>
	{
		public void Put(BVHTreeNode value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out BVHTreeNode value)
		{
			value = default(BVHTreeNode);
			return false;
		}
	}
}
