using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class ReliableNotificationDescription : MyEnumItem
{
	public bool IsRealmScoped { get; }

	public ReliableNotificationDescription(string id, int index, bool isRealmScoped)
		: base(null, 0)
	{
	}
}
