using Models.Data.Clan;
using Models.References.Clan;

namespace Models.Models.RegionUserClan;

public class CreateClanParamsModel
{
	private readonly RegionUserCreateClanData _data;

	public ClanEnterTypeDescription EnterType => null;

	public ClanLanguageDescription Language => null;

	public ClanEmblemDescription Emblem => null;

	public string Description => null;

	public CreateClanParamsModel(RegionUserCreateClanData data)
	{
	}

	public void Set(ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description)
	{
	}

	public void Unset()
	{
	}
}
