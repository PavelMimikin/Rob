using References.Attributes;

namespace Models.Models.Roulette
{
	[BinarySerializable]
	public enum RouletteBetType
	{
		Straight = 0,
		Split = 1,
		Street = 2,
		Basket = 3,
		Corner = 4,
		TopLine = 5,
		SixLine = 6,
		Dozen = 7,
		Column = 8,
		HighLow = 9,
		RedBlack = 10,
		OddEven = 11
	}
}
