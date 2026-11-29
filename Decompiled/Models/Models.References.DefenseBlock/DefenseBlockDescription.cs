using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DefenseBlock;

[BinarySerializable]
public class DefenseBlockDescription : MyEnumItem
{
	public int BaseDefensePoints { get; }

	public int DefenseModuleSlotsCount { get; }

	public int SpecialModuleSlotsCount { get; }

	public DefenseBlockDescription(string id, int index, int baseDefensePoints, int defenseModuleSlotsCount, int specialModuleSlotsCount)
		: base(null, 0)
	{
	}
}
