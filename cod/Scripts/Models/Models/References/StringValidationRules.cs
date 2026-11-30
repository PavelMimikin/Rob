namespace Models.References
{
	public static class StringValidationRules
	{
		public static bool GetIsLengthAllowed(string input, int fromValue, int toValue)
		{
			return false;
		}

		public static bool ContainsOnlyNumbers(string input)
		{
			return false;
		}

		public static bool GetIsFirstOrLastCharAreSpace(string input)
		{
			return false;
		}

		public static bool ContainsMoreThanTwoSpacesInRow(string input)
		{
			return false;
		}

		public static bool ContainsOnlyAZ09Space(string input)
		{
			return false;
		}

		public static bool ContainsOnlyAZ(string input)
		{
			return false;
		}
	}
}
