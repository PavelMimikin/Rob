using System.Runtime.CompilerServices;
using Game.Battle.Taxes.Clan;
using Game.Battle.Taxes.Settlement;
using Game.Global;
using Game.Shared.Models.Screens;
using Models.References;

namespace Game.Battle.Taxes.Dialog
{
	public class TaxCollectionDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly TabData<TaxType> _003CCurrentTab_003Ek__BackingField;

		public bool IsSendingRequest;

		public TabData<TaxType> CurrentTab
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentTab_003Ek__BackingField;
			}
		}

		public TaxCollectionSettlementModel SettlementModel { get; private set; }

		public TaxCollectionClanModel ClanModel { get; private set; }

		public LocationSettlementCashDescription LocationCashDescription { get; private set; }

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public void Open(LocationSettlementCashDescription locationCashDescription)
		{
		}

		public void Close()
		{
		}
	}
}
