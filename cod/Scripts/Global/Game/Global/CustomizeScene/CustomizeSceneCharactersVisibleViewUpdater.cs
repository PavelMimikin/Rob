using Core.Updater;
using Game.Global.SkinCenter.CharacterShadow;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;
using Models.Models.CustomizationModel;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneCharactersVisibleViewUpdater : IUpdater
	{
		private readonly CharacterTemporaryModel _characterModel;

		private readonly ISexModel _sexModel;

		private readonly ICustomizationCharacterView _maleView;

		private readonly ICustomizationCharacterView _femaleView;

		private readonly ISkinLoadingModel _maleLoadingModel;

		private readonly ISkinLoadingModel _femaleLoadingModel;

		private bool? _isActive;

		private bool? _isMaleSelected;

		public CustomizeSceneCharactersVisibleViewUpdater(CharacterTemporaryModel characterModel, ISexModel sexModel, ICustomizationCharacterView maleView, ICustomizationCharacterView femaleView, ISkinLoadingModel maleLoadingModel, ISkinLoadingModel femaleLoadingModel)
		{
		}

		public void Update()
		{
		}
	}
}
