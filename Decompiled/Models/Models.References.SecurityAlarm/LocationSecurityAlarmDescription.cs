using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.SecurityAlarm;

[BinarySerializable]
public class LocationSecurityAlarmDescription : MyEnumItem
{
	public int EntityId { get; }

	public LocationSecurityAlarmDescription(string id, int index, int entityId)
		: base(null, 0)
	{
	}
}
