using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Ban;

namespace Models.Messages
{
	public class SendReportMessage : Message
	{
		private readonly IPrimitiveData<long> _publicId;

		private readonly IPrimitiveData<ReportReasonDescription> _reason;

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public ReportReasonDescription Reason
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

		public SendReportMessage(long publicId, ReportReasonDescription reason)
		{
		}

		public SendReportMessage()
		{
		}
	}
}
