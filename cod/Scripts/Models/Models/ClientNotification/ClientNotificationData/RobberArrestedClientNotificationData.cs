using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class RobberArrestedClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.RobberArrested>, IData
	{
		private readonly IPrimitiveData<long> _publicId;

		private readonly IPrimitiveData<string> _name;

		private readonly IPrimitiveData<string> _clanTag;

		private readonly IPrimitiveData<bool> _isWanted;

		public ClientNotification.RobberArrested Value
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
