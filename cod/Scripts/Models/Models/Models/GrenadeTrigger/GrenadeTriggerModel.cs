using Framework.Replication.Data.Primitive;

namespace Models.Models.GrenadeTrigger
{
	public class GrenadeTriggerModel
	{
		private readonly IPrimitiveData<bool> _isTriggered;

		private long _triggerTs;

		public bool IsTriggered
		{
			get
			{
				return false;
			}
		}

		public long TriggerTs
		{
			get
			{
				return 0L;
			}
		}

		public GrenadeTriggerModel(IPrimitiveData<bool> isTriggered)
		{
		}

		public void Trigger(long now)
		{
		}
	}
}
