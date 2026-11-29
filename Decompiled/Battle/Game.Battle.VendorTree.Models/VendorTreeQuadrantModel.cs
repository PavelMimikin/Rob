using System.Collections.Generic;
using Framework.Core.Collections;

namespace Game.Battle.VendorTree.Models;

public class VendorTreeQuadrantModel
{
	private readonly ReadOnly.List<VendorTreeNodeModel> _allNodes;

	private readonly List<VendorTreeNodeModel> _children;

	public VendorTreeQuadrant Quadrant { get; }

	public ReadOnly.List<VendorTreeNodeModel> RootNodes { get; }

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
