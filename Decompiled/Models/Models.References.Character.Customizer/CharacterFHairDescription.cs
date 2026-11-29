using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterFHairDescription : MyEnumItem
{
	public bool IsHidden { get; }

	public bool NoHair { get; }

	public CharacterFHairDescription(string id, int index, bool isHidden, bool noHair)
		: base(null, 0)
	{
	}
}
