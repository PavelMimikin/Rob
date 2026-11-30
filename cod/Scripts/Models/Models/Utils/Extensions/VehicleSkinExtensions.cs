using Models.Models.OwnedItemsModel;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Utils.Extensions
{
	public static class VehicleSkinExtensions
	{
		public static bool CheckSelectSkin(CarDescription carDescription, IOwnedItemsModel<CarDescription> ownedCarsModel)
		{
			return false;
		}

		public static bool CheckSelectSkin(HelicopterDescription helicopterDescription, IOwnedItemsModel<HelicopterDescription> ownedHelicoptersModel)
		{
			return false;
		}
	}
}
