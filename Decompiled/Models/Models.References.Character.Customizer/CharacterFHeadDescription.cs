using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterFHeadDescription : MyEnumItem
{
	public bool IsHidden { get; }

	public CharacterFHeadDescription(string id, int index, bool isHidden)
		: base(null, 0)
	{
	}
}
