using Models.References.Clan;

namespace Models.Models.ClanSummaryData
{
	public interface IClanSummaryData
	{
		string Id { get; }

		string Name { get; }

		string Tag { get; }

		int MembersCount { get; }

		ClanEnterTypeDescription EnterType { get; }

		ClanLanguageDescription Language { get; }

		ClanEmblemDescription Emblem { get; }

		string Description { get; }

		string LeaderName { get; }

		int OwnedConquestObjectCount { get; }

		int OwnedConquestSectorsCount { get; }
	}
}
