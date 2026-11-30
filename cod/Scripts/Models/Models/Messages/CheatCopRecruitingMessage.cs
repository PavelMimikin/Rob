using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatCopRecruitingMessage : Message
	{
		private readonly IPrimitiveData<int> _recruitIgnoringLimits;

		public int RecruitIgnoringLimits
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatCopRecruitingMessage(int value)
		{
		}

		public CheatCopRecruitingMessage()
		{
		}
	}
}
