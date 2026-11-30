using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.Disposable;
using Game.UI;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.VendorTree.Models
{
	public class VendorTreeViewContext
	{
		[CompilerGenerated]
		private readonly Dictionary<string, RectTransform> _003CCustomNodesChildrenContainers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<VendorTreeNodeDescription, IDisposableContent<VendorTreeItemView>> _003CNodeContents_003Ek__BackingField;

		[TupleElementNames(new string[] { "child", "parent" })]
		[CompilerGenerated]
		private readonly Dictionary<ValueTuple<VendorTreeNodeModel, VendorTreeNodeModel>, IDisposableContent<VendorTreeEdgeView>> _003CEdgeContents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeEdgeView>> _003CRootEdgeContents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeBusEdgeView>> _003CBusEdgeContents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeBusEdgeView>> _003CRootBusEdgeContents_003Ek__BackingField;

		[TupleElementNames(new string[] { "children", "content" })]
		[CompilerGenerated]
		private readonly Dictionary<RectTransform, ValueTuple<List<VendorTreeNodeModel>, IDisposableContent<VendorTreeBusEdgeView>>> _003CCustomBusEdgeContents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClickableItemsModel<VendorTreeNodeDescription> _003CClickableItemsModel_003Ek__BackingField;

		public Dictionary<string, RectTransform> CustomNodesChildrenContainers
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomNodesChildrenContainers_003Ek__BackingField;
			}
		}

		public Dictionary<VendorTreeNodeDescription, IDisposableContent<VendorTreeItemView>> NodeContents
		{
			[CompilerGenerated]
			get
			{
				return _003CNodeContents_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "child", "parent" })]
		public Dictionary<ValueTuple<VendorTreeNodeModel, VendorTreeNodeModel>, IDisposableContent<VendorTreeEdgeView>> EdgeContents
		{
			[CompilerGenerated]
			get
			{
				return _003CEdgeContents_003Ek__BackingField;
			}
		}

		public Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeEdgeView>> RootEdgeContents
		{
			[CompilerGenerated]
			get
			{
				return _003CRootEdgeContents_003Ek__BackingField;
			}
		}

		public Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeBusEdgeView>> BusEdgeContents
		{
			[CompilerGenerated]
			get
			{
				return _003CBusEdgeContents_003Ek__BackingField;
			}
		}

		public Dictionary<VendorTreeNodeModel, IDisposableContent<VendorTreeBusEdgeView>> RootBusEdgeContents
		{
			[CompilerGenerated]
			get
			{
				return _003CRootBusEdgeContents_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "children", "content" })]
		public Dictionary<RectTransform, ValueTuple<List<VendorTreeNodeModel>, IDisposableContent<VendorTreeBusEdgeView>>> CustomBusEdgeContents
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomBusEdgeContents_003Ek__BackingField;
			}
		}

		public ClickableItemsModel<VendorTreeNodeDescription> ClickableItemsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClickableItemsModel_003Ek__BackingField;
			}
		}
	}
}
