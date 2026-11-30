using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class CriminalNeutralizedClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.CriminalNeutralized>, IData
	{
		private readonly IPrimitiveData<long> _publicId;

		private readonly IPrimitiveData<string> _name;

		private readonly IPrimitiveData<string> _clanTag;

		public ClientNotification.CriminalNeutralized Value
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
