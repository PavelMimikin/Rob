using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages
{
	public class SetTutorialStepMessage : Message
	{
		private readonly IPrimitiveData<TutorialStepDescription> _step;

		public TutorialStepDescription Step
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

		public SetTutorialStepMessage(TutorialStepDescription step)
		{
		}

		public SetTutorialStepMessage()
		{
		}
	}
}
