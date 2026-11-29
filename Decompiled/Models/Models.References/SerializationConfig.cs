using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class SerializationConfig
{
	public int MaxWeaponAmmoCount { get; }

	public int MaxArmorAmount { get; }

	public int MaxStackSize { get; }

	public int MaxCumulativePoints { get; }

	public int MaxDurability { get; }

	public int TransactionsMaxOrdersCount { get; }

	public int TransactionOrderIdMaxLength { get; }

	public int MaxOfAmmoAndArmor { get; }

	public int MaxItemPayload { get; }

	public int InboxMaxCount { get; }

	public int InboxIdMaxLength { get; }

	public SerializationConfig(int maxWeaponAmmoCount, int maxArmorAmount, int maxStackSize, int maxCumulativePoints, int maxDurability, int transactionsMaxOrdersCount, int transactionOrderIdMaxLength)
	{
	}
}
