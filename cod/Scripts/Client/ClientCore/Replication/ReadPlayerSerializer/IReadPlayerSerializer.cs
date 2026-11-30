using Framework.Core.BinaryStream;

namespace ClientCore.Replication.ReadPlayerSerializer
{
	public interface IReadPlayerSerializer
	{
		void ReadWhole(IBinaryReadStream stream, long tickIndex);

		void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex);
	}
}
