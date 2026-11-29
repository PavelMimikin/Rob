using Models.Data.Vehicle;
using Models.Models.OwnedItemsModel;
using Models.Models.SelectedVehicles;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Models.PlayerVehicles;

public class PlayerVehiclesModel
{
	public IOwnedItemsModel<CarDescription> OwnedCars { get; }

	public IOwnedItemsModel<HelicopterDescription> OwnedHelicopters { get; }

	public SelectedVehiclesModel<CarSlotDescription, CarDescription> SelectedCars { get; }

	public SelectedVehiclesModel<HelicopterSlotDescription, HelicopterDescription> SelectedHelicopters { get; }

	public PlayerVehiclesModel(PlayerVehiclesData data)
	{
	}

	public void Clear()
	{
	}
}
