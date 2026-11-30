using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages
{
	public class ChangeCodexEntryMessage : Message
	{
		private readonly IPrimitiveData<CodexDescription> _page;

		private readonly IPrimitiveData<bool> _isStarted;

		private readonly IPrimitiveData<bool> _isFinished;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CodexDescription Page
		{
			get
			{
				return null;
			}
		}

		public bool IsStarted
		{
			get
			{
				return false;
			}
		}

		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		public ChangeCodexEntryMessage(CodexDescription page, bool isStarted, bool isFinished)
		{
		}

		public ChangeCodexEntryMessage()
		{
		}
	}
}
