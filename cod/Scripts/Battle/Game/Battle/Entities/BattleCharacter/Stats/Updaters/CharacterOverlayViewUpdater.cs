using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.BattleCharacter.Stats;
using Game.Battle.UiUpdater;
using Game.Global.Clan.Model;
using Game.Global.Party;
using Game.Global.UI;
using Game.Global.UserColor;
using Models.Models.BattleCharacterSlots;
using Models.References;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Stats.Updaters
{
	public class CharacterOverlayViewUpdater : IUpdater
	{
		private readonly BattleCameraModel _cameraModel;

		private readonly RectTransform _hpBarsParent;

		private readonly IComponentInstantiateContent<CharacterOverlayStatView> _template;

		private readonly INow _now;

		private readonly HudSortedViewsModel _hudSortedViewsModel;

		private readonly UserColorViewDescriptions _userColorViewDescriptions;

		private readonly UnknownNickNameRuleViewDescription _unknownNickNameRuleViewDescription;

		private readonly ClanModel _clanModel;

		private readonly PartyModel _partyModel;

		private readonly HudLocalization _hudLocalization;

		private readonly LocationDescription _locationDescription;

		private readonly BattleModeDescription _battleMode;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly IRegisterDisposable _registerDisposable;

		private readonly OverlayModel _overlayModel;

		[TupleElementNames(new string[] { "Content", "SortedView" })]
		private readonly Dictionary<BattleCharacterSlotModel, ValueTuple<IDisposableContent<CharacterOverlayStatView>, SortedView>> _overlayViews;

		private readonly List<BattleCharacterSlotModel> _removeList;

		public CharacterOverlayViewUpdater(RectTransform hpBarsParent, IComponentInstantiateContent<CharacterOverlayStatView> template, INow now, HudSortedViewsModel hudSortedViewsModel, BattleModel battleModel, BattleModeDescription battleMode, UserColorViewDescriptions userColorViewDescriptions, UnknownNickNameRuleViewDescription unknownNickNameRuleViewDescription, ClanModel clanModel, PartyModel partyModel, HudLocalization hudLocalization, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateViews()
		{
		}

		private void AddUpdate()
		{
		}

		private void RemoveUpdate()
		{
		}

		private void UpdateView(CharacterOverlayStatView view, BattleCharacterSlotModel slot, CharacterOverlayModel model, float distance, string unknownNickName)
		{
		}

		private string GetNickName(BattleCharacterSlotModel slot, CharacterOverlayModel model, string unknownNickName, out bool isUnknownNickName)
		{
			isUnknownNickName = default(bool);
			return null;
		}

		private bool IsClanBattleAlly(BattleCharacterSlotModel slot)
		{
			return false;
		}
	}
}
