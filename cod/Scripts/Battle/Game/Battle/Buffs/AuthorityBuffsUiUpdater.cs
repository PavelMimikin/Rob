using System;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.Codex;
using Game.Global.UI;
using Game.UI;
using Models.References.RobberAuthority;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public class AuthorityBuffsUiUpdater : IUpdater
	{
		private readonly IComponentInstantiateContent<PercentBuffView> _buffTemplate;

		private readonly ClickableItemsModel<CodexBuffsDescription> _clickableItemsModel;

		private readonly Transform _buffParent;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CodexBuffsViewDescriptions _buffsViewDescriptions;

		private IDisposableContent<PercentBuffView> _sellLootRevenue;

		private IDisposableContent<PercentBuffView> _cargoExchangeRevenue;

		private IDisposableContent<PercentBuffView> _fakeLootDropAmount;

		public AuthorityBuffsUiUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void BonusUpdate(bool hasAuthority, RobberAuthorityLevelDescription level, Func<RobberAuthorityLevelDescription, float> bonusAmountFunc, CodexBuffsDescription buffDescription, ref IDisposableContent<PercentBuffView> view)
		{
		}
	}
}
