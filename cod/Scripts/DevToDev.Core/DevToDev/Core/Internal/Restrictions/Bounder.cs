namespace DevToDev.Core.Internal.Restrictions
{
	internal class Bounder : IBounder
	{
		public string MaxStringLength(string method, string argument, string value, int max)
		{
			return null;
		}

		public string DeleteNonPrintCharacters(string value)
		{
			return null;
		}
	}
}
