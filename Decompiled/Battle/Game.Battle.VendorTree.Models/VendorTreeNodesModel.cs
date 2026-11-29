using Framework.Core.Collections;
using Models.Models.Realm;

namespace Game.Battle.VendorTree.Models;

public class VendorTreeNodesModel
{
	private readonly VendorTreeNodeViewDescriptions _viewDescriptions;

	public ReadOnly.List<VendorTreeNodeModel> AllNodes { get; }

	public ReadOnly.Dictionary<VendorTreeQuadrant, VendorTreeQuadrantModel> RootNodesByQuadrant { get; }

	public VendorTreeNodesModel(VendorTreeNodeViewDescriptions viewDescriptions, RealmVersion realmVersion)
	{
	}

	public void Recalculate()
	{
	}
}
