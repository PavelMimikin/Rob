using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Roulette;

[BinarySerializable]
public class RoulettePhaseDescription : MyEnumItem
{
	public long Duration { get; }

	public RoulettePhaseDescription(string id, int index, long duration)
		: base(null, 0)
	{
	}
}
