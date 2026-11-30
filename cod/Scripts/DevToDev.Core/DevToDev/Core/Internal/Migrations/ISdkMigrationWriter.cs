namespace DevToDev.Core.Internal.Migrations
{
	internal interface ISdkMigrationWriter
	{
		bool IsReadyToWrite(string projectId);

		bool TryWrite(string projectId, DeviceMigrationData deviceMigrationData);
	}
}
