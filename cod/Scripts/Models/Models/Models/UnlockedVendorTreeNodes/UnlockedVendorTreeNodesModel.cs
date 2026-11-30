using Models.Data;
using Models.References.VendorTree;

namespace Models.Models.UnlockedVendorTreeNodes
{
	public class UnlockedVendorTreeNodesModel
	{
		private readonly UnlockedVendorTreeNodesData _data;

		public UnlockedVendorTreeNodesModel(UnlockedVendorTreeNodesData data)
		{
		}

		public bool Contains(VendorTreeNodeDescription description)
		{
			return false;
		}

		public void Add(VendorTreeNodeDescription description)
		{
		}

		public void Clear()
		{
		}
	}
}
