using System;
using Models.References.DefenseBlock;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder;

[BinarySerializable]
public class PlotBuildingDefenseSettingsDescription : MyEnumItem
{
	public bool CanBeRaided { get; }

	public DefenseBlockDescription DefenseBlock => null;

	public Func<DefenseBlockDescription> DefenseBlockFunc { get; }

	public PlotBuildingDefenseSettingsDescription(string id, int index, bool canBeRaided, Func<DefenseBlockDescription> defenseBlockFunc)
		: base(null, 0)
	{
	}
}
