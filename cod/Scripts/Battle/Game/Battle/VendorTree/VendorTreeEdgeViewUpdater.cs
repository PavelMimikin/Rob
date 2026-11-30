using Core.Updater;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeEdgeViewUpdater : IUpdater
	{
		private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes;

		private readonly VendorTreeNodeDescription _parentNodeDescription;

		private readonly VendorTreeBaseEdgeView _view;

		private readonly VendorTreeView _vendorTreeView;

		private Transform _parent;

		public VendorTreeEdgeViewUpdater(UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, VendorTreeNodeDescription parentNodeDescription, VendorTreeBaseEdgeView view, VendorTreeView vendorTreeView)
		{
		}

		public void Update()
		{
		}
	}
}
