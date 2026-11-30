using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class PrivateIdData : StringData
	{
		public const string EmptyValue = null;

		public PrivateIdData()
			: base(0)
		{
		}
	}
}
