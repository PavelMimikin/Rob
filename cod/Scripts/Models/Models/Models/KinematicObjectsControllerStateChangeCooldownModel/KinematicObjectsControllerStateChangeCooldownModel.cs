using Framework.Replication.Data.Primitive;

namespace Models.Models.KinematicObjectsControllerStateChangeCooldownModel
{
	public class KinematicObjectsControllerStateChangeCooldownModel : IKinematicObjectsControllerStateChangeCooldownModel
	{
		private readonly IPrimitiveData<long> _cooldownOverTs;

		private readonly long _cooldownDuration;

		public KinematicObjectsControllerStateChangeCooldownModel(IPrimitiveData<long> cooldownOverTs, long cooldownDuration)
		{
		}

		public bool IsActive(long now)
		{
			return false;
		}

		public void SetCooldown(long now)
		{
		}

		public void Clear()
		{
		}
	}
}
