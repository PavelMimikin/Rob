using Framework.Core.BinaryStream;
using Framework.Replication.PrimitiveSerializer;
using Framework.Value.Stream;
using Framework.Value.Values;
using Models.Models.Realm;

namespace Models.Data.Realm
{
	public sealed class RealmVersionSerializer : BoundedPrimitiveSerializer<RealmVersion>
	{
		public static readonly RealmVersionSerializer Instance;

		private RealmVersionSerializer()
			: base(default(RealmVersion), default(RealmVersion))
		{
		}

		public override void WriteBinary(RealmVersion value, IBinaryWriteStream stream)
		{
		}

		public override bool TryReadBinary(IBinaryReadStream stream, out RealmVersion value)
		{
			value = default(RealmVersion);
			return false;
		}

		public override void WriteValue(RealmVersion value, IStream stream)
		{
		}

		public override bool TryReadValue(IValue rawValue, out RealmVersion value)
		{
			value = default(RealmVersion);
			return false;
		}
	}
}
