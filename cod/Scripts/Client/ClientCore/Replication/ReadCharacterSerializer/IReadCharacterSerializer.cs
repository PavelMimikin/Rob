using Framework.Core.BinaryStream;

namespace ClientCore.Replication.ReadCharacterSerializer
{
	public interface IReadCharacterSerializer
	{
		void ReadWhole(IBinaryReadStream stream, long tickIndex);

		void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex);
	}
}
