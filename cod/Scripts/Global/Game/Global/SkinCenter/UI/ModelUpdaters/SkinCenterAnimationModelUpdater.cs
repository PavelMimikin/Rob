using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterAnimationModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly CharacterTabViewDescriptions _customizeAnimationDescription;

		private readonly AnimationModel _animationModel;

		public SkinCenterAnimationModelUpdater(SkinCenterDialogModel dialogModel, CharacterTabViewDescriptions customizeAnimationDescription)
		{
		}

		public void Update()
		{
		}

		private void UpdateByTab(SkinCenterTab tab)
		{
		}
	}
}
