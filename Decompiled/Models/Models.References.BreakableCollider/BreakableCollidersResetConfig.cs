using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BreakableCollider;

[BinarySerializable]
public class BreakableCollidersResetConfig : MyEnumItem
{
	public long ResetTime { get; }

	public long ProlongResetTime { get; }

	public BreakableCollidersResetConfig(string id, int index, long resetTime, long prolongResetTime)
		: base(null, 0)
	{
	}
}
