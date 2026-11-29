using Models.References.Party;

namespace Models.Messages.ReadyCheck;

public class BecomeRobberReadyCheckMessage : ReadyCheckMessage
{
	public override string Type => null;

	public BecomeRobberReadyCheckMessage(PartyReadyCheckStatusDescription status)
		: base(null)
	{
	}

	public BecomeRobberReadyCheckMessage()
		: base(null)
	{
	}
}
