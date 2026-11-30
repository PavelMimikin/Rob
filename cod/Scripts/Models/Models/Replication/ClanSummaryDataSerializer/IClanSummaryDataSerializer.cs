using Framework.Core.BinaryStream;
using Models.References.Clan;

namespace Models.Replication.ClanSummaryDataSerializer
{
	public interface IClanSummaryDataSerializer
	{
		void Write(IBinaryWriteStream stream, string id, string name, string tag, int membersCount, ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description, string leaderName, int ownedConquestObjectCount, int ownedConquestSectorsCount);

		void Write(IBinaryWriteStream stream, string name, string tag, int membersCount, ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description, string leaderName, int ownedConquestObjectCount, int ownedConquestSectorsCount);

		bool TryRead(IBinaryReadStream stream, out string id, out string name, out string tag, out int membersCount, out ClanEnterTypeDescription enterType, out ClanLanguageDescription language, out ClanEmblemDescription emblem, out string description, out string leaderName, out int ownedConquestObjectCount, out int ownedConquestSectorsCount);

		bool TryRead(IBinaryReadStream stream, out string name, out string tag, out int membersCount, out ClanEnterTypeDescription enterType, out ClanLanguageDescription language, out ClanEmblemDescription emblem, out string description, out string leaderName, out int ownedConquestObjectCount, out int ownedConquestSectorsCount);
	}
}
