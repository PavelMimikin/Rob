using Game.Global.Clan.Model;
using Game.Shared.Models.Screens;
using Models.References.Clan;

namespace Game.Global.Clan.ClanDialog;

public class ClanDialogModel : ScreenModel
{
	public bool NeedOpenIfClanCreated { get; set; }

	public TabData<ClanTabs> CurrentTab { get; }

	public TabData<ClanMembersTabs> CurrentMembersTab { get; }

	public ClanMemberSlotDescription SelectedParticipant { get; set; }

	public bool IsAnnouncementEdit { get; set; }

	public long ClanRequestsLastViewedTs { get; set; }

	public long LastAppointmentsTabClicked { get; set; }

	public long LastProtectionTabClicked { get; set; }

	public ProtectionContext LastShowdownsClickedProtectionContext { get; set; }

	public void ClearOnCloseOrTabChange()
	{
	}

	public void ClearOnClose()
	{
	}
}
