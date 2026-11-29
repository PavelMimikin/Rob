using Game.Battle.Inputs;
using Game.Shared.Models.Screens;
using Models.References.Realm;

namespace Game.Realm.ConquestSector.Model;

public class ConquestSectorDialogModel : ScreenModel
{
	public SectorDescription Sector { get; private set; }

	public InputModel ScheduleTooltipInputModel { get; }

	public bool IsButtonLoading { get; set; }

	public long Timer { get; set; }

	public bool IsBetsPhaseActive { get; set; }

	public bool AvailableByClan { get; set; }

	public bool AvailableByRank { get; set; }

	public bool AvailableByNeighbours { get; set; }

	public bool AvailableByMoney { get; set; }

	public bool IsButtonInteractive => false;

	public bool IsCancelInteractive => false;

	public bool CheckConditionByNeighbours { get; set; }

	public bool AlreadyHasAnyBet { get; set; }

	public bool ExpiringResource { get; set; }

	public bool AlreadyOwned { get; set; }

	public bool AlreadyPlacedBet { get; set; }

	public void OpenDialog(SectorDescription sector)
	{
	}
}
