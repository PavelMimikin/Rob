using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.StaticShapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsStaticHullShapeDataSerializer : ISerializer<StaticHullShapeData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		private readonly ISerializer<Quaternion> _quaternionSerializer;

		public void Put(StaticHullShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out StaticHullShapeData value)
		{
			value = default(StaticHullShapeData);
			return false;
		}
	}
}
