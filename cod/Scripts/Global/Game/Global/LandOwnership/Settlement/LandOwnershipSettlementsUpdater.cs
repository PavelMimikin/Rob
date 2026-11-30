using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Realm.SettlementBuilding;

namespace Game.Global.LandOwnership.Settlement
{
	public class LandOwnershipSettlementsUpdater : IUpdater
	{
		private class TaxCard
		{
			[CompilerGenerated]
			private readonly SettlementCardView _003CView_003Ek__BackingField;

			[CompilerGenerated]
			private readonly long _003CTaxEndTs_003Ek__BackingField;

			public SettlementCardView View
			{
				[CompilerGenerated]
				get
				{
					return _003CView_003Ek__BackingField;
				}
			}

			public long TaxEndTs
			{
				[CompilerGenerated]
				get
				{
					return _003CTaxEndTs_003Ek__BackingField;
				}
			}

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
}
