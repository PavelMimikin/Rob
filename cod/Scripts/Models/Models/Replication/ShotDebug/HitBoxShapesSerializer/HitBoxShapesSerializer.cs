using Framework.Core.BinaryStream;
using Models.HitBox.Data;
using Models.HitBox.Data.Shapes;

namespace Models.Replication.ShotDebug.HitBoxShapesSerializer
{
	public class HitBoxShapesSerializer : IHitBoxShapesSerializer
	{
		public void Encode(IBinaryWriteStream stream, HitBoxShapesData hitBoxShapesData)
		{
		}

		public bool TryDecode(IBinaryReadStream stream, out HitBoxShapesData hitBoxShapesData)
		{
			hitBoxShapesData = null;
			return false;
		}

		private void EncodeSphere(IBinaryWriteStream stream, HitBoxSphereShape sphere)
		{
		}

		private void EncodeCapsule(IBinaryWriteStream stream, HitBoxCapsuleShape capsule)
		{
		}

		private void EncodeBox(IBinaryWriteStream stream, HitBoxBoxShape box)
		{
		}

		private bool TryDecodeSphere(IBinaryReadStream stream, out HitBoxSphereShape sphere)
		{
			sphere = default(HitBoxSphereShape);
			return false;
		}

		private bool TryDecodeCapsule(IBinaryReadStream stream, out HitBoxCapsuleShape capsule)
		{
			capsule = default(HitBoxCapsuleShape);
			return false;
		}

		private bool TryDecodeBox(IBinaryReadStream stream, out HitBoxBoxShape box)
		{
			box = default(HitBoxBoxShape);
			return false;
		}
	}
}
