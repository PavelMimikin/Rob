using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsShapeLocalTransformDataSerializer : ISerializer<PhysicsShapeLocalTransformData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		private readonly ISerializer<Quaternion> _quaternionSerializer;

		public void Put(PhysicsShapeLocalTransformData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsShapeLocalTransformData value)
		{
			value = default(PhysicsShapeLocalTransformData);
			return false;
		}
	}
}
