using Game.Battle.Taxes.Clan;
using Game.Battle.Taxes.Settlement;
using Game.Global;
using Game.Shared.Models.Screens;
using Models.References;

namespace Game.Battle.Taxes.Dialog;

public class TaxCollectionDialogModel : ScreenModel
{
	public bool IsSendingRequest;

	public TabData<TaxType> CurrentTab { get; }

	public TaxCollectionSettlementModel SettlementModel { get; private set; }

	public TaxCollectionClanModel ClanModel { get; private set; }

	public LocationSettlementCashDescription LocationCashDescription { get; private set; }

	public int EntityId => 0;

	public void Open(LocationSettlementCashDescription locationCashDescription)
	{
	}

	public void Close()
	{
	}
}
