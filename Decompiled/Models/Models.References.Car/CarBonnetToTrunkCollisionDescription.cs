using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarBonnetToTrunkCollisionDescription : MyEnumItem
{
	public bool CanTurnAnotherCarWheels { get; }

	public bool WheelsCanBeTurned { get; }

	public CarBonnetToTrunkCollisionDescription(string id, int index, bool canTurnAnotherCarWheels, bool wheelsCanBeTurned)
		: base(null, 0)
	{
	}
}
