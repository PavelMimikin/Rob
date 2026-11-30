namespace DevToDev.Core.Internal.Restrictions
{
	internal interface IBounder
	{
		string MaxStringLength(string method, string argument, string value, int max);

		string DeleteNonPrintCharacters(string value);
	}
}
