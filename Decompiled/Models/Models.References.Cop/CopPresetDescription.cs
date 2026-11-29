using System;
using Models.References.Car;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cop;

[BinarySerializable]
public class CopPresetDescription : MyEnumItem
{
	public Func<PoliceBadgeDescription> PriceBadgeFunc { get; }

	public PoliceBadgeDescription PriceBadge => null;

	public int PriceAmount { get; }

	public Func<CopCustomizeDescription> CustomizeFunc { get; }

	public CopCustomizeDescription Customize => null;

	public CopEquipDescription Equip { get; }

	public Func<CarDescription> CarFunc { get; }

	public CarDescription Car => null;

	public bool HasPrice => false;

	public CopPresetDescription(string id, int index, Func<PoliceBadgeDescription> priceBadgeFunc, int priceAmount, Func<CopCustomizeDescription> customizeFunc, CopEquipDescription equip, Func<CarDescription> carFunc)
		: base(null, 0)
	{
	}
}
