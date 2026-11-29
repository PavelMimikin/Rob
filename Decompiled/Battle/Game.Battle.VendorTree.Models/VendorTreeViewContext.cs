using System.Collections.Generic;
using Content.Disposable;
using Game.UI;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.VendorTree.Models;

public class VendorTreeViewContext
{
	public Dictionary<string, RectTransform> CustomNodesChildrenContainers { get; }

	public Dictionary<VendorTreeNodeDescription, IDisposableContent<VendorTreeItemView>> NodeContents { get; }

	public Dictionary<(VendorTreeNodeModel child, VendorTreeNodeModel parent), IDisposableContent<VendorTreeEdgeView>> EdgeContents { get; }

	public Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeEdgeView>> RootEdgeContents { get; }

	public Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeBusEdgeView>> BusEdgeContents { get; }

	public Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeBusEdgeView>> RootBusEdgeContents { get; }

	public Dictionary<RectTransform, (List<VendorTreeNodeModel> children, IDisposableContent<VendorTreeBusEdgeView> content)> CustomBusEdgeContents { get; }

	public ClickableItemsModel<VendorTreeNodeDescription> ClickableItemsModel { get; }
}
