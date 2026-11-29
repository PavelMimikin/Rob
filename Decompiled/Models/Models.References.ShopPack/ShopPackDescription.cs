using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.ShopPack;

[BinarySerializable]
public class ShopPackDescription : MyEnumItem
{
	public IReadOnlyList<ShopPackItemDescription> Contents { get; }

	public int CryptoCoinsPrice { get; }

	public long AvailabilityStartTs { get; }

	public long AvailabilityEndTs { get; }

	public bool IsPermanent { get; }

	public bool IsHidden { get; }

	public bool HasPrice => false;

	public bool HasIndividualTimer => false;

	public ShopPackDescription(string id, int index, IReadOnlyList<ShopPackItemDescription> contents, int cryptoCoinsPrice, long availabilityStartTs, long availabilityEndTs, bool isPermanent, bool isHidden)
		: base(null, 0)
	{
	}

	public bool IsAvailableByTimer(long now)
	{
		return false;
	}
}
