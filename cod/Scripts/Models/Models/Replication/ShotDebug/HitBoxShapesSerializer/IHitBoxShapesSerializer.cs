using Framework.Core.BinaryStream;
using Models.HitBox.Data;

namespace Models.Replication.ShotDebug.HitBoxShapesSerializer
{
	public interface IHitBoxShapesSerializer
	{
		void Encode(IBinaryWriteStream stream, HitBoxShapesData hitBoxShapesData);

		bool TryDecode(IBinaryReadStream stream, out HitBoxShapesData hitBoxShapesData);
	}
}
