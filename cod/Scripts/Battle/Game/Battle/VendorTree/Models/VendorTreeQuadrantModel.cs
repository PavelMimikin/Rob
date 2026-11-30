using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;

namespace Game.Battle.VendorTree.Models
{
	public class VendorTreeQuadrantModel
	{
		[CompilerGenerated]
		private readonly VendorTreeQuadrant _003CQuadrant_003Ek__BackingField;

		private readonly ReadOnly.List<VendorTreeNodeModel> _allNodes;

		private readonly List<VendorTreeNodeModel> _children;

		[CompilerGenerated]
		private readonly ReadOnly.List<VendorTreeNodeModel> _003CRootNodes_003Ek__BackingField;

		public VendorTreeQuadrant Quadrant
		{
			[CompilerGenerated]
			get
			{
				return _003CQuadrant_003Ek__BackingField;
			}
		}

		public ReadOnly.List<VendorTreeNodeModel> RootNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CRootNodes_003Ek__BackingField;
			}
		}

		public VendorTreeQuadrantModel(VendorTreeQuadrant quadrant, ReadOnly.List<VendorTreeNodeModel> allNodes)
		{
		}

		public void Recalculate(int startPosX)
		{
		}

		private void UpdateQuadrantRecursive(VendorTreeNodeModel node)
		{
		}

		private int Comparison(VendorTreeNodeModel x, VendorTreeNodeModel y)
		{
			return 0;
		}
	}
}
