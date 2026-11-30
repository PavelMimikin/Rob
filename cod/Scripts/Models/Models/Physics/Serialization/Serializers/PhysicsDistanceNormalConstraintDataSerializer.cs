using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Constraints.Data;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsDistanceNormalConstraintDataSerializer : ISerializer<DistanceNormalConstraintData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		private readonly ISerializer<PhysicsBodyId> _bodyIdSerializer;

		public void Put(DistanceNormalConstraintData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out DistanceNormalConstraintData value)
		{
			value = default(DistanceNormalConstraintData);
			return false;
		}
	}
}
