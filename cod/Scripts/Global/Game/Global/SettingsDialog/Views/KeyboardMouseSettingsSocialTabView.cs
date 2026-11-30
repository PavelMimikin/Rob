using Game.Global.Chat;
using UI;
using UnityEngine;

namespace Game.Global.SettingsDialog.Views
{
	public class KeyboardMouseSettingsSocialTabView : SettingsTabView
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

		[field: Space]
		[field: SerializeField]
		public ToggleStateView StreamerMode { get; private set; }

		[field: SerializeField]
		public StepperView StreamerSoftware { get; private set; }

		[field: SerializeField]
		public InputFieldView StreamerSoftwareIp { get; private set; }

		[field: SerializeField]
		public InputFieldView StreamerSoftwarePort { get; private set; }

		[field: SerializeField]
		public InputFieldView StreamerSoftwareSecret { get; private set; }

		[field: SerializeField]
		public InputFieldView StreamerSoftwareSourceName { get; private set; }

		public bool HasFocusedInputField
		{
			get
			{
				return false;
			}
		}
	}
}
