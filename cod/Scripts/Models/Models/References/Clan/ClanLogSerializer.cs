using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;

namespace Models.References.Clan
{
	public class ClanLogSerializer : ISerializer<ClanLogValue>
	{
		public void Put(ClanLogValue value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out ClanLogValue value)
		{
			value = null;
			return false;
		}

		private void WriteNickname(string nickname, IBinaryWriteStream stream)
		{
		}

		private bool TryReadNickname(out string nickname, IBinaryReadStream stream)
		{
			nickname = null;
			return false;
		}

		private void WriteClanRank(ClanRankDescription clanRank, IBinaryWriteStream stream)
		{
		}

		private bool TryReadClanRank(out ClanRankDescription clanRank, IBinaryReadStream stream)
		{
			clanRank = null;
			return false;
		}

		private void WritePublicId(long publicId, IBinaryWriteStream stream)
		{
		}

		private bool TryReadPublicId(out long publicId, IBinaryReadStream stream)
		{
			publicId = default(long);
			return false;
		}
	}
}
