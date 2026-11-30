using Core.Updater;
using Game.Global.SkinCenter.UI.Models;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterBreadcrumbViewUpdater : IUpdater
	{
		private readonly SkinCenterBreadcrumbModel _breadcrumbModel;

		private readonly SkinCenterBreadcrumbView _breadcrumbView;

		private int _updateIterator;

		public SkinCenterBreadcrumbViewUpdater(SkinCenterBreadcrumbModel breadcrumbModel, SkinCenterBreadcrumbView breadcrumbView)
		{
		}

		public void Update()
		{
		}
	}
}
