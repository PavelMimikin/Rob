using System.Collections.Generic;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Realm.SettlementBuilding;

namespace Game.Global.LandOwnership.Settlement;

public class LandOwnershipSettlementsUpdater : IUpdater
{
	private class TaxCard
	{
		public SettlementCardView View { get; }

		public long TaxEndTs { get; }

		public long ShownSecondsLeft { get; set; }

		public TaxCard(SettlementCardView view, long taxEndTs)
		{
		}
	}

	private readonly INow _now;

	private readonly List<TaxCard> _taxCards;

	public LandOwnershipSettlementsUpdater(GlobalModel globalModel, LandOwnershipSettlementView planningSettlementView, PooledLoadedComponentContent<SettlementCardView> template, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, SettlementBuildingViewDescriptions settlementBuildingViewDescriptions)
	{
	}

	public void Update()
	{
	}
}
