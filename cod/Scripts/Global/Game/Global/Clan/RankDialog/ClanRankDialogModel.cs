using System.Runtime.CompilerServices;
using Core;
using Game.Shared.Models.Screens;
using Models.References.Clan;

namespace Game.Global.Clan.RankDialog
{
	public class ClanRankDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly TabData<IdentifiedProperty<ClanRankDescription>> _003CSelection_003Ek__BackingField;

		public TabData<IdentifiedProperty<ClanRankDescription>> Selection
		{
			[CompilerGenerated]
			get
			{
				return _003CSelection_003Ek__BackingField;
			}
		}

		public ClanMemberSlotDescription Slot { get; private set; }

		public void Open(ClanMemberSlotDescription slot)
		{
		}
	}
}
