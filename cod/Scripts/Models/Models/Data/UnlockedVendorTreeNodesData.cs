using Framework.Replication.Data.Set;
using Framework.Replication.PrimitiveSerializer;
using Models.References.VendorTree;

namespace Models.Data
{
	public class UnlockedVendorTreeNodesData : SetData<VendorTreeNodeDescription>
	{
		public UnlockedVendorTreeNodesData()
			: base(0, (IPrimitiveSerializer<VendorTreeNodeDescription>)null)
		{
		}
	}
}
