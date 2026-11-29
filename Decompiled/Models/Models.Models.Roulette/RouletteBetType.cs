using References.Attributes;

namespace Models.Models.Roulette;

[BinarySerializable]
public enum RouletteBetType
{
	Straight,
	Split,
	Street,
	Basket,
	Corner,
	TopLine,
	SixLine,
	Dozen,
	Column,
	HighLow,
	RedBlack,
	OddEven
}
