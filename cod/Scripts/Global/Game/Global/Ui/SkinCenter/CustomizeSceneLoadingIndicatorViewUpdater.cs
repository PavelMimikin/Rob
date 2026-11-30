using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Views;

namespace Game.Global.UI.SkinCenter
{
	public class CustomizeSceneLoadingIndicatorViewUpdater : IUpdater
	{
		private readonly SkinCenterContainerView _view;

		private readonly ISkinLoadingModel[] _skinLoadingModels;

		public CustomizeSceneLoadingIndicatorViewUpdater(SkinCenterContainerView view, ISkinLoadingModel[] skinLoadingModels)
		{
		}

		public void Update()
		{
		}
	}
}
