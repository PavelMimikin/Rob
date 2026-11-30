using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.DetentionPoints;

namespace Models.ClientNotification.ClientNotificationData
{
	public class DetentionPointsIncreasedClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.DetentionPointsIncreased>, IData
	{
		private readonly IPrimitiveData<DetentionPointsActionTypeDescription> _actionType;

		public ClientNotification.DetentionPointsIncreased Value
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
