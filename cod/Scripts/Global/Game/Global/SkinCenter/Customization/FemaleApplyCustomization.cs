using System;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.Customization.Views;
using Game.Global.SkinCenter.ViewDescriptions.Character;

namespace Game.Global.SkinCenter.Customization
{
	public class FemaleApplyCustomization : IApplyCustomization, IDisposable
	{
		private readonly CharacterCustomizationViewModel _characterCustomizationViewModel;

		private readonly CharacterCustomizationView _customizationView;

		private readonly SkinLoadingModel<CustomizationFemaleSnapshotModel> _loadingModel;

		private readonly CustomizationColorModel _customizationColorModel;

		public FemaleApplyCustomization(CharacterCustomizationViewModel characterCustomizationViewModel, CharacterCustomizationView customizationView, SkinLoadingModel<CustomizationFemaleSnapshotModel> loadingModel, CustomizerViewDescription customizerViewDescription)
		{
		}

		public void Apply()
		{
		}

		private static void UpdateCharacterViewModel(CharacterCustomizationViewModel viewModel, CustomizationFemaleSnapshotModel snapshot)
		{
		}

		private static void UpdateColorModel(CustomizationColorModel colorModel, CustomizationFemaleSnapshotModel snapshot)
		{
		}

		public void Dispose()
		{
		}
	}
}
