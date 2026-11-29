using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class ChangeCodexEntryMessage : Message
{
	private readonly IPrimitiveData<CodexDescription> _page;

	private readonly IPrimitiveData<bool> _isStarted;

	private readonly IPrimitiveData<bool> _isFinished;

	public override string Type => null;

	public CodexDescription Page => null;

	public bool IsStarted => false;

	public bool IsFinished => false;

	public ChangeCodexEntryMessage(CodexDescription page, bool isStarted, bool isFinished)
	{
	}

	public ChangeCodexEntryMessage()
	{
	}
}
