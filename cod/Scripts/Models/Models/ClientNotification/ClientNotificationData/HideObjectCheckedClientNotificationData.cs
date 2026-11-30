using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class HideObjectCheckedClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.HideObjectChecked>, IData
	{
		private readonly IPrimitiveData<bool> _isEmpty;

		public ClientNotification.HideObjectChecked Value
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
