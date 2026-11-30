using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class CriminalFledClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.CriminalFled>, IData
	{
		private readonly IPrimitiveData<long> _publicId;

		private readonly IPrimitiveData<string> _name;

		private readonly IPrimitiveData<string> _clanTag;

		public ClientNotification.CriminalFled Value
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
