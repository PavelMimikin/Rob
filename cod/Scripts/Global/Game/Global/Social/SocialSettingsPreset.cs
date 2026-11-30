using UnityEngine;

namespace Game.Global.Social
{
	[CreateAssetMenu(fileName = "SocialSettingsPreset", menuName = "ScriptableObjects/Settings/SocialSettingsPreset")]
	public class SocialSettingsPreset : ScriptableObject
	{
		[field: SerializeField]
		public bool AutoApplyEnterToLocationInvite { get; private set; }

		[field: SerializeField]
		public bool AutoApplyBecomeRobberInvite { get; private set; }

		[field: SerializeField]
		public bool AutoApplyPoliceReinforcementInvite { get; private set; }

		[field: SerializeField]
		public SocialModel.PermittedSocialGroups PrivateChatAvailable { get; set; }

		[field: SerializeField]
		public SocialModel.PermittedSocialGroups FriendRequests { get; set; }

		[field: SerializeField]
		public SocialModel.PermittedSocialGroups InvitationsToTheGroup { get; set; }

		[field: SerializeField]
		public SocialModel.PermittedSocialGroups InvitationsToTheClan { get; set; }

		[field: SerializeField]
		public bool ShowKillLogs { get; private set; }
	}
}
