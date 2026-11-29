using System.Collections.Generic;
using Game.Realm.Map.Selection;
using Game.Shared.Models.Screens;
using Models.References.Realm;

namespace Game.Realm.BuySettlement;

public class BuySettlementDialogModel : ScreenModel
{
	public RealmSelection.Settlement Settlement { get; private set; }

	public Dictionary<TierDescription, Dictionary<string, int>> ItemAmountsForSettlementPrice { get; }

	public void OpenDialog(RealmSelection.Settlement settlement)
	{
	}

	public void CloseDialog()
	{
	}
}
