using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models.Realm;

namespace Game.Battle.VendorTree.Models
{
	public class VendorTreeNodesModel
	{
		private readonly VendorTreeNodeViewDescriptions _viewDescriptions;

		[CompilerGenerated]
		private readonly ReadOnly.List<VendorTreeNodeModel> _003CAllNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<VendorTreeQuadrant, VendorTreeQuadrantModel> _003CRootNodesByQuadrant_003Ek__BackingField;

		public ReadOnly.List<VendorTreeNodeModel> AllNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CAllNodes_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<VendorTreeQuadrant, VendorTreeQuadrantModel> RootNodesByQuadrant
		{
			[CompilerGenerated]
			get
			{
				return _003CRootNodesByQuadrant_003Ek__BackingField;
			}
		}

		public VendorTreeNodesModel(VendorTreeNodeViewDescriptions viewDescriptions, RealmVersion realmVersion)
		{
		}

		public void Recalculate()
		{
		}
	}
}
