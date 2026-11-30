using Game.Shared.Models.Screens;
using Models.References.Clan;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsDialogModel : ScreenModel
	{
		public bool ShowClanDialogAfterClose { get; private set; }

		public string Name { get; set; }

		public string Tag { get; set; }

		public string Description { get; set; }

		public ClanLanguageDescription Language { get; set; }

		public ClanEnterTypeDescription EnterType { get; set; }

		public bool IsNameValid { get; set; }

		public bool IsTagValid { get; set; }

		public string OccupiedTag { get; set; }

		public string OccupiedName { get; set; }

		public int PagesCount { get; set; }

		public int CurrentPage { get; set; }

		public int EmblemIndex { get; private set; }

		public ClanEmblemDescription Emblem { get; private set; }

		public bool IsClanCreating { get; set; }

		public void Open(bool showClanDialogAfterClose)
		{
		}

		public void SetEmblem(int index)
		{
		}

		public void SetEmblem(ClanEmblemDescription emblem)
		{
		}
	}
}
