using Framework.Replication.Enum;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class InventoryCellsSizeDescription : MyEnumItem
{
	public int LineLength { get; }

	public int LinesCount { get; }

	public bool IsClient { get; }

	public ReadOnlyEnum<InventorySlotDescription> Slots { get; }

	public InventoryCellsSizeDescription(string id, int index, int lineLength, int linesCount, bool isClient)
		: base(null, 0)
	{
	}

	public (int, int) IndexToCoordinates(int index)
	{
		return default;
	}

	public int CoordinatesToIndex(int x, int y)
	{
		return 0;
	}
}
