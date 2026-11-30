using Framework.Replication.Data.Primitive;

namespace Models.Models.ClanLog
{
	public class ClanLogModel
	{
		private readonly ByteArrayData _data;

		public bool HasData
		{
			get
			{
				return false;
			}
		}

		public byte[] LogData
		{
			get
			{
				return null;
			}
		}

		public ClanLogModel(ByteArrayData data)
		{
		}

		public void Set(byte[] bytes)
		{
		}

		public void Unset()
		{
		}
	}
}
