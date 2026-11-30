namespace DevToDev.Utils
{
	internal interface IValidator
	{
		bool ValidateNull<T>(string methodName, string valueName, T value);

		bool ValidateNullOrEmpty(string methodName, string valueName, string value);
	}
}
