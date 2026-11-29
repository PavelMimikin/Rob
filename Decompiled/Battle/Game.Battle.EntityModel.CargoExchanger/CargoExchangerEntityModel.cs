using Game.Battle.Markers;
using Models.Models.CargoExchanger;

namespace Game.Battle.EntityModel.CargoExchanger;

public class CargoExchangerEntityModel : EntityModel
{
	public CargoExchangerModel ServerModel { get; }

	public TriggerFirstLookMarkerModel TriggerFirstLookMarkerModel { get; }

	public CargoExchangerEntityModel(int id, CargoExchangerModel serverModel)
		: base(0)
	{
	}
}
