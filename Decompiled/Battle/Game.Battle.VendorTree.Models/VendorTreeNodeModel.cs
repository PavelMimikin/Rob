using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.VendorTree.Models;

public class VendorTreeNodeModel
{
	private readonly VendorTreeNodeViewDescriptions _viewDescriptions;

	private readonly List<VendorTreeNodeModel> _children;

	public VendorTreeQuadrant Quadrant { get; set; }

	public VendorTreeNodeDescription Description { get; }

	public VendorTreeNodeViewDescription ViewDescription { get; set; }

	public ReadOnly.List<VendorTreeNodeModel> Children { get; }

	public ReadOnly.List<VendorTreeNodeModel> Parents { get; }

	public Vector2Int Coords
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool IsRoot => false;

	public VendorTreeNodeModel(VendorTreeNodeDescription description, List<VendorTreeNodeModel> children, List<VendorTreeNodeModel> parents)
	{
	}

	public void Resort()
	{
	}

	public void RecalculateGlobalCoordsRecursive(ref int posX, int posY)
	{
	}

	private int Comparison(VendorTreeNodeModel x, VendorTreeNodeModel y)
	{
		return 0;
	}
}
