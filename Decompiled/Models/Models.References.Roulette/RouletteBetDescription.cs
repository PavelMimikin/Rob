using Models.Models.Roulette;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Roulette;

[BinarySerializable]
public class RouletteBetDescription : MyEnumItem
{
	public RouletteBetType Type { get; }

	public RouletteBetDescription(string id, int index, RouletteBetType type)
		: base(null, 0)
	{
	}
}
