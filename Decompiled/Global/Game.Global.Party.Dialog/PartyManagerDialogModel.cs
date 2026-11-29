using System.Collections.Generic;
using Game.Shared.Models.Screens;

namespace Game.Global.Party.Dialog;

public class PartyManagerDialogModel : ScreenModel
{
	public int ContextMenuCallerIndex;

	public PartyMemberModel SelectedMember;

	public bool IsKickRequested;

	public bool IsMakeLeaderRequested;

	public bool IsInviteRequested;

	public bool IsLeaveRequested;

	public bool IsClanInviteRequested;

	public TabData<PartyManagerTab> CurrentTab { get; }

	public List<PartyMemberModel> PartyMemberModels { get; }

	public List<PartyInviteModel> PartyInviteModels { get; }
}
