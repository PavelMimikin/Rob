using Game.Global.Chat;
using UI;
using UnityEngine;

namespace Game.Global.SettingsDialog.Views
{
	public class TouchSettingsSocialTabView : SettingsTabView
	{
		[field: SerializeField]
		public ChatSettingsView ChatSettingsView { get; private set; }

		[field: SerializeField]
		public ToggleStateView AutoApplyEnterToLocationInvite { get; private set; }

		[field: SerializeField]
		public ToggleStateView AutoApplyBecomeRobberInvite { get; private set; }

		[field: SerializeField]
		public ToggleStateView AutoApplyPoliceReinforcementInvite { get; private set; }

		[field: SerializeField]
		public StepperView PrivateChatAvailable { get; private set; }

		[field: SerializeField]
		public StepperView FriendRequests { get; private set; }

		[field: SerializeField]
		public StepperView InvitationsToTheGroup { get; private set; }

		[field: SerializeField]
		public StepperView InvitationsToTheClan { get; private set; }
	}
}
