using System.Runtime.CompilerServices;
using Game.Global.Clan.Model;
using Game.Shared.Models.Screens;
using Models.References.Clan;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly TabData<ClanTabs> _003CCurrentTab_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TabData<ClanMembersTabs> _003CCurrentMembersTab_003Ek__BackingField;

		public bool NeedOpenIfClanCreated { get; set; }

		public TabData<ClanTabs> CurrentTab
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentTab_003Ek__BackingField;
			}
		}

		public TabData<ClanMembersTabs> CurrentMembersTab
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentMembersTab_003Ek__BackingField;
			}
		}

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
}
