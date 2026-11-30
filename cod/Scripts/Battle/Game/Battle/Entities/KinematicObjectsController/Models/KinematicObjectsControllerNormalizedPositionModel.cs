namespace Game.Battle.Entities.KinematicObjectsController.Models
{
	public class KinematicObjectsControllerNormalizedPositionModel
	{
		public float NormalizedPosition { get; set; }

		public bool IsLerpStateActive { get; set; }

		public long LerpStateEndTs { get; set; }
	}
}
