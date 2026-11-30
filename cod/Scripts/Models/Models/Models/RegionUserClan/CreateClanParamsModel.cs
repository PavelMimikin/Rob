using Models.Data.Clan;
using Models.References.Clan;

namespace Models.Models.RegionUserClan
{
	public class CreateClanParamsModel
	{
		private readonly RegionUserCreateClanData _data;

		public ClanEnterTypeDescription EnterType
		{
			get
			{
				return null;
			}
		}

		public ClanLanguageDescription Language
		{
			get
			{
				return null;
			}
		}

		public ClanEmblemDescription Emblem
		{
			get
			{
				return null;
			}
		}

		public string Description
		{
			get
			{
				return null;
			}
		}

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
}
