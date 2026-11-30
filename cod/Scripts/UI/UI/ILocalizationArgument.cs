namespace UI
{
	internal interface ILocalizationArgument<in T>
	{
		bool SetValue(T value);
	}
}
