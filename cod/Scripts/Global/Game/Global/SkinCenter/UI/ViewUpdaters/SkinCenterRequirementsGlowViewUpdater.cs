using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ViewUpdaters
{
	public class SkinCenterRequirementsGlowViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterDialogRequirementsView _view;

		private SkinCenterTab _lastTab;

		private string _currentId;

		private bool _wasRequirement;

		public SkinCenterRequirementsGlowViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, SkinCenterDialogRequirementsView view)
		{
		}

		public void Update()
		{
		}

		private string GetCurrentId()
		{
			return null;
		}
	}
}
