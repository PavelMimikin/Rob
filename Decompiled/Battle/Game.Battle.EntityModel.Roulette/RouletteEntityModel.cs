using ClientCore.DataTickModel;
using Models.Models.Roulette;

namespace Game.Battle.EntityModel.Roulette;

public class RouletteEntityModel : EntityModel
{
	private readonly IDataTickModel _dataTickModel;

	public RouletteClientModel ClientModel { get; }

	public RouletteModel ServerModel { get; }

	public long LastUpdateTickIndex => 0L;

	public RouletteEntityModel(int entityId, RouletteModel serverModel, IDataTickModel dataTickModel)
		: base(0)
	{
	}
}
