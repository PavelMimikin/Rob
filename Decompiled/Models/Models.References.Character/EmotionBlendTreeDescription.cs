using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class EmotionBlendTreeDescription : MyEnumItem
{
	public int AnimationContentId { get; }

	public EmotionBlendTreeDescription(string id, int index, int animationContentId)
		: base(null, 0)
	{
	}
}
