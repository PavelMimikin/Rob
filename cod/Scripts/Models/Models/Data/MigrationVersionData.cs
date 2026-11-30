using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class MigrationVersionData : IntData
	{
		public const string Key = "migration_version";

		public MigrationVersionData()
			: base(0, 0)
		{
		}
	}
}
