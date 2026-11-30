using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Shared.Models.Screens;

namespace Game.Global.Party.Dialog
{
	public class PartyManagerDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly TabData<PartyManagerTab> _003CCurrentTab_003Ek__BackingField;

		public int ContextMenuCallerIndex;

		public PartyMemberModel SelectedMember;

		[CompilerGenerated]
		private readonly List<PartyMemberModel> _003CPartyMemberModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<PartyInviteModel> _003CPartyInviteModels_003Ek__BackingField;

		public bool IsKickRequested;

		public bool IsMakeLeaderRequested;

		public bool IsInviteRequested;

		public bool IsLeaveRequested;

		public bool IsClanInviteRequested;

		public TabData<PartyManagerTab> CurrentTab
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentTab_003Ek__BackingField;
			}
		}

		public List<PartyMemberModel> PartyMemberModels
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyMemberModels_003Ek__BackingField;
			}
		}

		public List<PartyInviteModel> PartyInviteModels
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyInviteModels_003Ek__BackingField;
			}
		}
	}
}
