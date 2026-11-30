using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Messages.Clan
{
	public class ChangeMemberRankClanMessage : Message
	{
		private readonly IPrimitiveData<long> _memberPublicId;

		private readonly IPrimitiveData<ClanRankDescription> _rankDescription;

		public long MemberPublicId
		{
			get
			{
				return 0L;
			}
		}

		public ClanRankDescription RankDescription
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public ChangeMemberRankClanMessage(long publicId, ClanRankDescription rankDescription)
		{
		}

		public ChangeMemberRankClanMessage()
		{
		}
	}
}
