using Framework.Replication.Enum;
using Models.References.BreakableCollider;

namespace Models.Replication.EntityStreamReader
{
	public class BreakableColliderSetEntityStreamReader : LocationEntityStreamReader<BreakableColliderSetDescription>
	{
		public BreakableColliderSetEntityStreamReader(ReadOnlyEnum<BreakableColliderSetDescription> @enum)
			: base((ReadOnlyEnum<BreakableColliderSetDescription>)null)
		{
		}

		protected override int GetEntityId(BreakableColliderSetDescription description)
		{
			return 0;
		}
	}
}
