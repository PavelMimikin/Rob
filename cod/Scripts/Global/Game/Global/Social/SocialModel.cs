using Framework.Replication.Data.Primitive;
using Models.Models.SocialModels;

namespace Game.Global.Social
{
	public class SocialModel
	{
		public enum PermittedSocialGroups
		{
			All = 0,
			Nobody = 1
		}

		private readonly IPrimitiveData<PrivateChatFilterDescription> _privateChatAvailable;

		public bool AutoApplyEnterToLocationInvite { get; set; }

		public bool AutoApplyBecomeRobberInvite { get; set; }

		public bool AutoApplyPoliceReinforcementInvite { get; set; }

		public PrivateChatFilterDescription PrivateChatAvailable
		{
			get
			{
				return null;
			}
		}

		public PermittedSocialGroups FriendRequests { get; set; }

		public PermittedSocialGroups InvitationsToTheGroup { get; set; }

		public PermittedSocialGroups InvitationsToTheClan { get; set; }

		public SocialModel(IPrimitiveData<PrivateChatFilterDescription> privateChatAvailable)
		{
		}
	}
}
