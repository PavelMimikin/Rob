using Framework.Replication.Data.Primitive;

namespace Models.Data.Party
{
	public class PartyIdData : StringData
	{
		public const string EmptyValue = null;

		public PartyIdData()
			: base(0)
		{
		}
	}
}
