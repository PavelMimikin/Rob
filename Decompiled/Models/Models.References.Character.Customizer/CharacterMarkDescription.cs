using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterMarkDescription : MyEnumItem
{
	public bool IsHidden { get; }

	public CharacterMarkDescription(string id, int index, bool isHidden)
		: base(null, 0)
	{
	}
}
