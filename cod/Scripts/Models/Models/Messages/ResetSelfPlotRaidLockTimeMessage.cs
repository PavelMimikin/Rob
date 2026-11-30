using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class ResetSelfPlotRaidLockTimeMessage : Message
	{
		private readonly IPrimitiveData<long> _ownerPublicId;

		public long OwnerPublicId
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

		public ResetSelfPlotRaidLockTimeMessage(long ownerEntityId)
		{
		}

		public ResetSelfPlotRaidLockTimeMessage()
		{
		}
	}
}
