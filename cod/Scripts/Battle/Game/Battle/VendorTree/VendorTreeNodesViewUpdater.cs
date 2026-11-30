using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.VendorTree.Models;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeNodesViewUpdater : IUpdater
	{
		private readonly VendorTreeNodesModel _model;

		private readonly VendorTreeViewContext _viewContext;

		private readonly VendorTreeNodeViewDescriptions _viewDescriptions;

		private readonly VendorTreeSettingsViewDescription _settingsViewDescription;

		private readonly VendorTreeView _treeView;

		private readonly RectTransform _dialogContainer;

		private bool _needResort;

		public VendorTreeNodesViewUpdater(VendorTreeNodesModel model, VendorTreeViewContext viewContext, VendorTreeNodeViewDescriptions viewDescriptions, VendorTreeSettingsViewDescription settingsViewDescription, VendorTreeView treeView, RectTransform dialogContainer, IRegisterDisposable disposable)
		{
		}

		private void OnBecomeDirty()
		{
		}

		public void Update()
		{
		}

		private void UpdateViews()
		{
		}

		private void UpdateBusView(IDisposableContent<VendorTreeBusEdgeView> busContent, IReadOnlyList<VendorTreeNodeModel> children, RectTransform parentTransform, bool isTop)
		{
		}
	}
}
