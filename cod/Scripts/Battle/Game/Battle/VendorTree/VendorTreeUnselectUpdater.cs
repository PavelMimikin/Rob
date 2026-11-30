using Core.Updater;
using Game.Battle.VendorTree.Models;
using UnityEngine.UI;

namespace Game.Battle.VendorTree
{
	public class VendorTreeUnselectUpdater : IUpdater
	{
		private readonly VendorTreeDialogModel _model;

		private readonly ScrollRect _scrollView;

		private float _normalizedZoom;

		public VendorTreeUnselectUpdater(VendorTreeDialogModel model, ScrollRect scrollView)
		{
		}

		public void Update()
		{
		}
	}
}
