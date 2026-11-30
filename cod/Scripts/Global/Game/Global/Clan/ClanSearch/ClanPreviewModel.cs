using Models.References.Clan;

namespace Game.Global.Clan.ClanSearch
{
	public struct ClanPreviewModel
	{
		public string Id;

		public string Tag;

		public string Name;

		public int ReputationPoints;

		public int MembersCount;

		public ClanEmblemDescription Emblem;

		public ClanLanguageDescription Language;

		public ClanEnterTypeDescription EnterType;

		public int ConquestObjectsCount;

		public int ConquestSectorsCount;

		public string Description;

		public string Leader;
	}
}
