using Framework.Core.Collections;
using Models.Models.BreachEntity;
using Models.Models.CopEquipBox;
using Models.Models.InteractableObjectOpened;
using Models.Models.Vehicle;

namespace Models.Utils.Extensions
{
	public static class RefillEquipExtensions
	{
		public static bool TryGetInteractableObject(int entityId, ReadOnly.Dictionary<int, VehicleModel> vehicles, ReadOnly.Dictionary<int, CopEquipBoxModel> copEquipBoxes, ReadOnly.Dictionary<int, BreachEntityModel> breachEntities, out InteractableObjectOpenedModel interactableObject)
		{
			interactableObject = null;
			return false;
		}

		public static bool TryGetInteractEntityId(int entityId, ReadOnly.Dictionary<int, VehicleModel> vehicles, ReadOnly.Dictionary<int, CopEquipBoxModel> copEquipBoxes, ReadOnly.Dictionary<int, BreachEntityModel> breachEntities, out int interactEntityId)
		{
			interactEntityId = default(int);
			return false;
		}

		public static bool TryGetInteractableObjectForCleanup(int entityId, ReadOnly.Dictionary<int, VehicleModel> vehicles, ReadOnly.Dictionary<int, CopEquipBoxModel> copEquipBoxes, out InteractableObjectOpenedModel interactableObject)
		{
			interactableObject = null;
			return false;
		}
	}
}
