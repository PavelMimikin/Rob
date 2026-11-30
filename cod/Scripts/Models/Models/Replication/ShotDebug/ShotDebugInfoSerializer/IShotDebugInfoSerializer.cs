using Framework.Core.BinaryStream;
using Models.Models.ShotDebugInfoModel;

namespace Models.Replication.ShotDebug.ShotDebugInfoSerializer
{
	public interface IShotDebugInfoSerializer
	{
		void Encode(ShotDebugInfo shotDebugInfo, IBinaryWriteStream stream);

		bool TryDecode(IBinaryReadStream stream, out ShotDebugInfo shotDebugInfo);
	}
}
