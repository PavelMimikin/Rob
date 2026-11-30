using System;
using Core.Updater;
using Game.Common;
using Game.Global.Prison;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Game.Global.Tattoo;
using Models.References.GlobalProgression;
using Models.References.Inventory;
using UnityEngine.Localization;

namespace Game.Global.Reputation
{
	public class ReputationItemInfoUpdater : IUpdater
	{
		private readonly ReputationDialogView _view;

		private readonly ReputationViewModel _viewModel;

		private readonly CustomizerViewDescription _customizer;

		private readonly WeaponSkinViewDescriptions _weapons;

		private readonly EmotionViewDescriptions _emotions;

		private readonly CarSkinViewDescriptions _cars;

		private readonly HelicopterSkinViewDescriptions _helicopters;

		private readonly TattooUnlockInfoViewDescriptions _tattoos;

		private ImprisonmentAwardItemDescription _awardItemDescription;

		private readonly TattooViewDescriptions _tattooDescriptions;

		public ReputationItemInfoUpdater(ReputationDialogView view, ReputationViewModel viewModel, GlobalScreenContent content)
		{
		}

		public void Update()
		{
		}

		private ValueTuple<RarityItem, LocalizedString> GetItemInfo(ImprisonmentAwardItemDescription current)
		{
			return default(ValueTuple<RarityItem, LocalizedString>);
		}

		private void ApplyTattoo()
		{
		}
	}
}
