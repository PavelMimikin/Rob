using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterFMakeupDescription : MyEnumItem
{
	public bool IsHidden { get; }

	public bool IsClear { get; }

	public CharacterFMakeupDescription(string id, int index, bool isHidden, bool isClear)
		: base(null, 0)
	{
	}
}
