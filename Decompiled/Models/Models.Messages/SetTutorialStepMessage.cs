using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class SetTutorialStepMessage : Message
{
	private readonly IPrimitiveData<TutorialStepDescription> _step;

	public TutorialStepDescription Step => null;

	public override string Type => null;

	public SetTutorialStepMessage(TutorialStepDescription step)
	{
	}

	public SetTutorialStepMessage()
	{
	}
}
