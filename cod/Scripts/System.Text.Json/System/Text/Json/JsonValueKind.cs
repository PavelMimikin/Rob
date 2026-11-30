namespace System.Text.Json
{
	public enum JsonValueKind : byte
	{
		Undefined = 0,
		Object = 1,
		Array = 2,
		String = 3,
		Number = 4,
		True = 5,
		False = 6,
		Null = 7
	}
}
