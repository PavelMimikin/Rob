using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class TakeSettlementTaxClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.TakeSettlementTax>, IData
	{
		private readonly IPrimitiveData<long> _publicId;

		private readonly IPrimitiveData<string> _name;

		private readonly IPrimitiveData<string> _clanTag;

		public ClientNotification.TakeSettlementTax Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
