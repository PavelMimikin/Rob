using System.Collections.Generic;
using Models.References.Emotion;

namespace Models.Messages.Emotion;

public class CheatSetEmotionsMessage : BaseSetEmotionsMessage
{
	public override string Type => null;

	public CheatSetEmotionsMessage(IReadOnlyDictionary<EmotionSlotDescription, EmotionDescription> emotions)
		: base(null)
	{
	}

	public CheatSetEmotionsMessage()
		: base(null)
	{
	}
}
