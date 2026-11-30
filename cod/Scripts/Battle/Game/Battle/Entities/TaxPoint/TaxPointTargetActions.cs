using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Battle.Taxes.Dialog;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Models.References;
using UnityEngine.Localization;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxPointTargetActions
	{
		private readonly LocationSettlementCashDescription _settlementCashDescription;

		private readonly GlobalModel _globalModel;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly TaxCollectionDialogModel _taxCollectionDialogModel;

		[CompilerGenerated]
		private readonly TargetAction _003CTakeTaxes_003Ek__BackingField;

		public TargetAction TakeTaxes
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeTaxes_003Ek__BackingField;
			}
		}

		public TaxPointTargetActions(LocationSettlementCashDescription settlementCashDescription, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
		{
		}

		private void OpenTaxCollectionDialog()
		{
		}

		private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
