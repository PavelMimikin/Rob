using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data.Hull;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsHullFaceDataSerializer : ISerializer<HullFaceData>
	{
		public void Put(HullFaceData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out HullFaceData value)
		{
			value = default(HullFaceData);
			return false;
		}
	}
}
