using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Targets;
using Models.References.Location;
using UnityEngine.Localization;

namespace Game.Battle.Use
{
	public class UseViewUpdater : IUpdater
	{
		private readonly PreferredTargetModel _preferredTargetModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationDescription _locationDescription;

		private readonly UseView _useView;

		private readonly CarSkinViewDescriptions _carSkinViewDescriptions;

		private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions;

		private readonly HintTipKeys _hintTipKeys;

		private readonly HideObjectViewDescriptions _hideObjectViewDescriptions;

		private readonly INow _now;

		public UseViewUpdater(PreferredTargetModel preferredTargetModel, IBattleEntitiesModel battleEntitiesModel, INow now, LocationDescription locationDescription, UseView useView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool HasIntentionToLeaveVehicle(PlayerEntityModel player)
		{
			return false;
		}

		private void UpdateVehicleLeaveView(PlayerEntityModel player)
		{
		}

		private LocalizedString GetVehicleNameByEntityModel(IEntityModel entityModel)
		{
			return null;
		}

		private void UpdateHideObjectView(PlayerEntityModel player)
		{
		}

		private void UpdateTargetItem(ITargetObject targetObject, ITargetProvider target)
		{
		}

		private static void UpdateMultiTargetItem(bool objectValid, UseHintView view, ITargetActionItem item)
		{
		}

		private void UpdateInvalidNotification(ITargetProvider target)
		{
		}

		private void UpdateTargetItemViewRare(TargetName target)
		{
		}

		private void UpdateTargetItemViewName(TargetName target)
		{
		}

		private void DisableTargetItemView()
		{
		}
	}
}
