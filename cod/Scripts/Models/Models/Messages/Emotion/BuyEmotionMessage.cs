using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Emotion;

namespace Models.Messages.Emotion
{
	public class BuyEmotionMessage : Message
	{
		private readonly IPrimitiveData<EmotionDescription> _emotion;

		public EmotionDescription Emotion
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

		public BuyEmotionMessage(EmotionDescription emotion)
		{
		}

		public BuyEmotionMessage()
		{
		}
	}
}
