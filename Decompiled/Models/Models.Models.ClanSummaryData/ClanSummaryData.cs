using Models.References.Clan;

namespace Models.Models.ClanSummaryData;

public class ClanSummaryData : IClanSummaryData
{
	public string Id { get; }

	public string Name { get; }

	public string Tag { get; }

	public int MembersCount { get; }

	public ClanEnterTypeDescription EnterType { get; }

	public ClanLanguageDescription Language { get; }

	public ClanEmblemDescription Emblem { get; }

	public string Description { get; }

	public string LeaderName { get; }

	public int OwnedConquestObjectCount { get; }

	public int OwnedConquestSectorsCount { get; }

	public ClanSummaryData(string id, string name, string tag, int membersCount, ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description, string leaderName, int ownedConquestObjectCount, int ownedConquestSectorsCount)
	{
	}
}
