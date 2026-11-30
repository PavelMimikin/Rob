using Framework.Core.BinaryStream;

namespace ClientCore.Replication.ReadBattleEntitiesSerializer
{
	public interface IReadBattleEntitiesSerializer
	{
		void ReadWhole(IBinaryReadStream stream, long tickIndex);

		void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex);
	}
}
