using Models.Models.BreakeColliderModel;
using Models.Models.PositionModel;
using Models.Models.ProlongedInteraction;
using Models.Models.ProlongedInteractionHandler;
using Models.Models.WorldEntities;

namespace Models.Models.YawTowardsWorldObjects
{
	public class YawTowardsWorldObjectsModel
	{
		private readonly IPositionModel _characterPosition;

		private readonly BreakColliderModel _breakColliderModel;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		public YawTowardsWorldObjectsModel(IPositionModel characterPosition, BreakColliderModel breakColliderModel, ProlongedInteractionModel prolongedInteractionModel)
		{
		}

		public bool TryGetYawTowardsObjectOfInteractionIfAny(WorldEntitiesModel worldEntitiesModel, CommonProlongedInteractionHandlersModel prolongedInteractionHandlers, out float yaw)
		{
			yaw = default(float);
			return false;
		}

		private float GetCharactersYawTowardsObject(float objectX, float objectZ)
		{
			return 0f;
		}
	}
}
