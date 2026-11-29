using References.Attributes;

namespace Models.References.PoopPile;

[BinarySerializable]
public class PoopPileConfig
{
	public int UsersLimit { get; }

	public long RemovePoopPileTime { get; }

	public PoopPileConfig(int usersLimit, long removePoopPileTime)
	{
	}
}
