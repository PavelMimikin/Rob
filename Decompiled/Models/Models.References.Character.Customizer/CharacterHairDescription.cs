using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterHairDescription : MyEnumItem
{
	public bool IsHidden { get; }

	public bool NoHair { get; }

	public CharacterHairDescription(string id, int index, bool isHidden, bool noHair)
		: base(null, 0)
	{
	}
}
