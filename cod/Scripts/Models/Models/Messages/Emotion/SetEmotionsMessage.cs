using System.Collections.Generic;
using Models.References.Emotion;

namespace Models.Messages.Emotion
{
	public class SetEmotionsMessage : BaseSetEmotionsMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SetEmotionsMessage(IReadOnlyDictionary<EmotionSlotDescription, EmotionDescription> emotions)
			: base(null)
		{
		}

		public SetEmotionsMessage()
			: base(null)
		{
		}
	}
}
