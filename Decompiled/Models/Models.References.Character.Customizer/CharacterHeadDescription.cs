using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterHeadDescription : MyEnumItem
{
	public bool IsHidden { get; }

	public CharacterHeadDescription(string id, int index, bool isHidden)
		: base(null, 0)
	{
	}
}
