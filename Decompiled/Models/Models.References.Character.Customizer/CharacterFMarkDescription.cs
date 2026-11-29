using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterFMarkDescription : MyEnumItem
{
	public bool IsHidden { get; }

	public CharacterFMarkDescription(string id, int index, bool isHidden)
		: base(null, 0)
	{
	}
}
