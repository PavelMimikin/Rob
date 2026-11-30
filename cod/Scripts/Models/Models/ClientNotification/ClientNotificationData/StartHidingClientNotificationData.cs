using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References.HideObject;

namespace Models.ClientNotification.ClientNotificationData
{
	public class StartHidingClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.StartHiding>, IData
	{
		private readonly IPrimitiveData<LocationHideObjectDescription> _hideObject;

		public ClientNotification.StartHiding Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public StartHidingClientNotificationData(ReadOnlyEnum<LocationHideObjectDescription> hideObjectDescriptions)
		{
		}
	}
}
