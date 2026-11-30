using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data.Common;
using Unity.Mathematics;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsPlaneDataSerializer : ISerializer<PlaneData>
	{
		private readonly ISerializer<float3> _vector3Serializer;

		public void Put(PlaneData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PlaneData value)
		{
			value = default(PlaneData);
			return false;
		}
	}
}
