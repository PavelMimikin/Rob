using System.Collections.Generic;
using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Emotion;

namespace Models.Messages.Emotion
{
	public abstract class BaseSetEmotionsMessage : Message
	{
		private readonly ReferenceMapData<EmotionSlotDescription, IPrimitiveData<EmotionDescription>> _emotions;

		protected BaseSetEmotionsMessage(IReadOnlyDictionary<EmotionSlotDescription, EmotionDescription> emotions)
		{
		}

		protected BaseSetEmotionsMessage()
		{
		}

		public EmotionDescription GetSlotEmotion(EmotionSlotDescription slot)
		{
			return null;
		}
	}
}
