namespace Models.Models.KinematicObjectsControllerStateChangeCooldownModel
{
	public interface IKinematicObjectsControllerStateChangeCooldownModel
	{
		bool IsActive(long now);

		void SetCooldown(long now);

		void Clear();
	}
}
