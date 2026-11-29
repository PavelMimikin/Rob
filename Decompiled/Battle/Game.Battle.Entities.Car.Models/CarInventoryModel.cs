using Models.Models.PrimitiveModel;
using Models.References.Car;

namespace Game.Battle.Entities.Car.Models;

public class CarInventoryModel
{
	private readonly IPrimitiveModel<bool> _hasCargo;

	private readonly IPrimitiveModel<bool> _hasFreeCargoSlot;

	public int Id { get; }

	public CarDescription Description { get; }

	public bool IsRented { get; }

	public bool HasCargo => false;

	public bool HasFreeCargoSlot => false;

	public CarInventoryModel(int carId, CarDescription description, IPrimitiveModel<bool> hasCargo, IPrimitiveModel<bool> hasFreeCargoSlot, bool isRented)
	{
	}
}
