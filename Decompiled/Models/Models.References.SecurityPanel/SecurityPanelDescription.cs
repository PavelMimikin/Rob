using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.SecurityPanel;

[BinarySerializable]
public class SecurityPanelDescription : MyEnumItem
{
	public long RepairTime { get; }

	public long HackTime { get; }

	public SecurityPanelDescription(string id, int index, long repairTime, long hackTime)
		: base(null, 0)
	{
	}
}
