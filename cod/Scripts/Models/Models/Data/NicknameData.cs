using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class NicknameData : StringData
	{
		public const string EmptyValue = null;

		public NicknameData()
			: base(0)
		{
		}
	}
}
