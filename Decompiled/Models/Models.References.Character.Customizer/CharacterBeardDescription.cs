using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterBeardDescription : MyEnumItem
{
	public Func<CharacterSexDescription> SexDescriptionFunc { get; }

	public CharacterSexDescription SexDescription => null;

	public bool IsHidden { get; }

	public bool NoBeard { get; }

	public CharacterBeardDescription(string id, int index, Func<CharacterSexDescription> sexDescriptionFunc, bool isHidden, bool noBeard)
		: base(null, 0)
	{
	}
}
