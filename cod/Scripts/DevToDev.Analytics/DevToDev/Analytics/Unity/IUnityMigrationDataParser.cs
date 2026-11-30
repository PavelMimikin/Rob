using DevToDev.Core.Internal.Migrations;

namespace DevToDev.Analytics.Unity
{
	internal interface IUnityMigrationDataParser
	{
		DeviceMigrationData Parse(string json);
	}
}
