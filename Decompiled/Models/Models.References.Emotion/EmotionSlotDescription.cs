using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Emotion;

public class EmotionSlotDescription : EnumItem
{
	private static readonly Enum<EmotionSlotDescription> _enum;

	public static ReadOnlyEnum<EmotionSlotDescription> Enum => null;

	public static EmotionSlotDescription Slot0 { get; }

	public static EmotionSlotDescription Slot1 { get; }

	public static EmotionSlotDescription Slot2 { get; }

	public static EmotionSlotDescription Slot3 { get; }

	public static EmotionSlotDescription Slot4 { get; }

	public static EmotionSlotDescription Slot5 { get; }

	public static EmotionSlotDescription Slot6 { get; }

	public static EmotionSlotDescription Slot7 { get; }

	private EmotionSlotDescription(string id)
		: base(null, 0)
	{
	}
}
