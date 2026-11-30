using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Types;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsRigidBodyDataSerializer : ISerializer<RigidBodyData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		private readonly ISerializer<Quaternion> _quaternionSerializer;

		private readonly ISerializer<ShapeType> _shapeTypeSerializer;

		public void Put(RigidBodyData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out RigidBodyData value)
		{
			value = default(RigidBodyData);
			return false;
		}
	}
}
