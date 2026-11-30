namespace Models.Models.KinematicObjectsControllerStateChangeCooldownModel
{
	public class KinematicObjectsControllerStateChangeNoCooldownModel : IKinematicObjectsControllerStateChangeCooldownModel
	{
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
