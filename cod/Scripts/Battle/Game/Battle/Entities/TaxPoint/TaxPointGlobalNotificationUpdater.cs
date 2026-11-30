using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.Sectors;
using Models.References;
using Models.References.Realm;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxPointGlobalNotificationUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly INow _now;

		private readonly LocalizedString _takeSettlementTaxReady;

		private readonly Text _hiddenInfoLabel;

		[TupleElementNames(new string[] { "sector", "settlement" })]
		private readonly Dictionary<ValueTuple<SectorDescription, SettlementDescription>, bool> _ownedSettlements;

		private readonly object[] _takeSettlementTaxReadyArguments;

		public TaxPointGlobalNotificationUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, LocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}

		private string GetSettlementName(SectorDescription sector, SettlementDescription settlement)
		{
			return null;
		}
	}
}
