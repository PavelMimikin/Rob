using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Ban;

namespace Models.Messages;

public class SendReportMessage : Message
{
	private readonly IPrimitiveData<long> _publicId;

	private readonly IPrimitiveData<ReportReasonDescription> _reason;

	public long PublicId => 0L;

	public ReportReasonDescription Reason => null;

	public override string Type => null;

	public SendReportMessage(long publicId, ReportReasonDescription reason)
	{
	}

	public SendReportMessage()
	{
	}
}
