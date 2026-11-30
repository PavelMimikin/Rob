using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.VendorTree.Models
{
	public class VendorTreeNodeModel
	{
		private readonly VendorTreeNodeViewDescriptions _viewDescriptions;

		private readonly List<VendorTreeNodeModel> _children;

		[CompilerGenerated]
		private readonly VendorTreeNodeDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.List<VendorTreeNodeModel> _003CChildren_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.List<VendorTreeNodeModel> _003CParents_003Ek__BackingField;

		public VendorTreeQuadrant Quadrant { get; set; }

		public VendorTreeNodeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public VendorTreeNodeViewDescription ViewDescription { get; set; }

		public ReadOnly.List<VendorTreeNodeModel> Children
		{
			[CompilerGenerated]
			get
			{
				return _003CChildren_003Ek__BackingField;
			}
		}

		public ReadOnly.List<VendorTreeNodeModel> Parents
		{
			[CompilerGenerated]
			get
			{
				return _003CParents_003Ek__BackingField;
			}
		}

		public Vector2Int Coords { get; private set; }

		public bool IsRoot
		{
			get
			{
				return false;
			}
		}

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
}
