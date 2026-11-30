using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.Replication.EntityStreamReader
{
	public abstract class LocationEntityStreamReader<T> : IEntityStreamReader where T : class, IEnumItem
	{
		private readonly ReadOnlyEnum<T> _enum;

		protected LocationEntityStreamReader(ReadOnlyEnum<T> @enum)
		{
		}

		public bool TryReadWithParams(IBinaryReadStream stream, out int entityId)
		{
			entityId = default(int);
			return false;
		}

		public bool TryReadWithoutParams(IBinaryReadStream stream, out int entityId)
		{
			entityId = default(int);
			return false;
		}

		protected abstract int GetEntityId(T description);
	}
}
