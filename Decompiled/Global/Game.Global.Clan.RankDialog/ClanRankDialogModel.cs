using Core;
using Game.Shared.Models.Screens;
using Models.References.Clan;

namespace Game.Global.Clan.RankDialog;

public class ClanRankDialogModel : ScreenModel
{
	public TabData<IdentifiedProperty<ClanRankDescription>> Selection { get; }

	public ClanMemberSlotDescription Slot { get; private set; }

	public void Open(ClanMemberSlotDescription slot)
	{
	}
}
