namespace DevToDev.Core.External.Dependencies.Providers
{
	internal interface IApplicationProvider
	{
		string GetBundle();

		string GetApplicationVersion();

		string GetApplicationBuildVersion();
	}
}
