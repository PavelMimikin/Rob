using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data.Hull;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsHullHalfEdgeDataSerializer : ISerializer<HullHalfEdgeData>
	{
		public void Put(HullHalfEdgeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out HullHalfEdgeData value)
		{
			value = default(HullHalfEdgeData);
			return false;
		}
	}
}
