using Models.Models.InteractEntity;
using Models.Models.WorldEntities;

namespace Models.Utils.Extensions
{
	public static class SubscribeEntityInteractExtension
	{
		public static bool TryGetInteractForSubscribeEntity(this WorldEntitiesModel worldEntitiesModel, int subscribeEntityId, out IInteractEntityModel interactEntityModel)
		{
			interactEntityModel = null;
			return false;
		}
	}
}
