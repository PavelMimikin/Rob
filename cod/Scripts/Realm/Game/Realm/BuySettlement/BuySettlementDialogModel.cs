using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Realm.Map.Selection;
using Game.Shared.Models.Screens;
using Models.References.Realm;

namespace Game.Realm.BuySettlement
{
	public class BuySettlementDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly Dictionary<TierDescription, Dictionary<string, int>> _003CItemAmountsForSettlementPrice_003Ek__BackingField;

		public RealmSelection.Settlement Settlement { get; private set; }

		public Dictionary<TierDescription, Dictionary<string, int>> ItemAmountsForSettlementPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CItemAmountsForSettlementPrice_003Ek__BackingField;
			}
		}

		public void OpenDialog(RealmSelection.Settlement settlement)
		{
		}

		public void CloseDialog()
		{
		}
	}
}
