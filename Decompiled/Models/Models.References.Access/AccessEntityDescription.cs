using System;
using Models.References.GrandHeist;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Access;

[BinarySerializable]
public class AccessEntityDescription : MyEnumItem
{
	public long CastTime { get; }

	public long AccessGettingDuration { get; }

	public long AccessResetDuration { get; }

	public int AccessResetCopSalaryReward { get; }

	public Func<InventoryItemDescription> AccessItemFunc { get; }

	public InventoryItemDescription AccessItem => null;

	public Func<GrandHeistDescription> GrandHeistDescriptionFunc { get; }

	public GrandHeistDescription GrandHeistDescription => null;

	public AccessEntityDescription(string id, int index, long castTime, long accessGettingDuration, long accessResetDuration, int accessResetCopSalaryReward, Func<InventoryItemDescription> accessItemFunc, Func<GrandHeistDescription> grandHeistDescriptionFunc)
		: base(null, 0)
	{
	}
}
