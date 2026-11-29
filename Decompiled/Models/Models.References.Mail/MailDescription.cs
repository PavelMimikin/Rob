using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Mail;

[BinarySerializable]
public class MailDescription : MyEnumItem
{
	public bool IsRealm { get; }

	public long ExpirationTime { get; }

	public bool IsPurchase { get; }

	public MailDescription(string id, int index, bool isRealm, long expirationTime, bool isPurchase)
		: base(null, 0)
	{
	}
}
