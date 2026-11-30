using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.GrandHeist;

namespace Models.ClientNotification.ClientNotificationData
{
	public class GrandHeistClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.GrandHeist>, IData
	{
		private readonly IPrimitiveData<GrandHeistDescription> _grandHeist;

		public ClientNotification.GrandHeist Value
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
