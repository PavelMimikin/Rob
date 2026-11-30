using Framework.Core.BinaryStream;
using Models.Models.ShotDebugInfoModel;
using Models.Replication.ShotDebug.HitBoxShapesSerializer;

namespace Models.Replication.ShotDebug.ShotDebugInfoSerializer
{
	public class ShotDebugInfoSerializer : IShotDebugInfoSerializer
	{
		private readonly IHitBoxShapesSerializer _hitBoxShapesSerializer;

		public void Encode(ShotDebugInfo shotDebugInfo, IBinaryWriteStream stream)
		{
		}

		public bool TryDecode(IBinaryReadStream stream, out ShotDebugInfo shotDebugInfo)
		{
			shotDebugInfo = null;
			return false;
		}

		private void EncodePart(IBinaryWriteStream stream, ShotPartDebugInfo part)
		{
		}

		private bool TryDecodePart(IBinaryReadStream stream, out ShotPartDebugInfo part)
		{
			part = null;
			return false;
		}
	}
}
