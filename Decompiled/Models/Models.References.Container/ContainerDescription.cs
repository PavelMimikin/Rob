using System;
using System.Collections.Generic;
using Framework.Replication.EnumItem;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Container;

[BinarySerializable]
public class ContainerDescription : EnumItem
{
	public Func<ContainerTypeDescription> TypeFunc { get; }

	public ContainerTypeDescription Type => null;

	public Func<ContainerDrillDescription> DrillFunc { get; }

	public ContainerDrillDescription Drill => null;

	public long UnlockTime { get; }

	public Lazy<IReadOnlyDictionary<CumulativeItemTypeDescription, int>> PointsByCumulativeItem { get; }

	public ContainerDescription(string id, int index, Func<ContainerTypeDescription> typeFunc, Func<ContainerDrillDescription> drillFunc, long unlockTime, Lazy<IReadOnlyDictionary<CumulativeItemTypeDescription, int>> pointsByCumulativeItem)
		: base(null, 0)
	{
	}
}
