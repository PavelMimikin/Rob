using Framework.Replication.Enum;
using Models.References.Car;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarBonnetToTrunkCollisionDescriptions
{
	private static readonly Enum<CarBonnetToTrunkCollisionDescription> _enum;

	public static ReadOnlyEnum<CarBonnetToTrunkCollisionDescription> Enum => null;

	public static CarBonnetToTrunkCollisionDescription Default { get; }

	public static CarBonnetToTrunkCollisionDescription Police { get; }

	private static CarBonnetToTrunkCollisionDescription New(string id, bool canTurnAnotherCarWheels, bool wheelsCanBeTurned)
	{
		return null;
	}
}
