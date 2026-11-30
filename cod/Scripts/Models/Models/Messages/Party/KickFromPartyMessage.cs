using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Party
{
	public class KickFromPartyMessage : Message
	{
		private readonly IPrimitiveData<long> _publicId;

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public KickFromPartyMessage(long publicId)
		{
		}

		public KickFromPartyMessage()
		{
		}
	}
}
