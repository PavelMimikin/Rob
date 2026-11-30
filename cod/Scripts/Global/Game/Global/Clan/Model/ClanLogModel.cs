using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Game.Global.Clan.Model
{
	public class ClanLogModel
	{
		private readonly ByteArrayData _data;

		private readonly ClanLogSerializer _serializer;

		private byte[] _cachedLogData;

		private ClanLogValue _cachedLogValue;

		public byte[] LogData
		{
			get
			{
				return null;
			}
		}

		public ClanLogModel(ByteArrayData data, ClanLogSerializer serializer)
		{
		}

		public bool TryGet(out ClanLogValue result)
		{
			result = null;
			return false;
		}
	}
}
