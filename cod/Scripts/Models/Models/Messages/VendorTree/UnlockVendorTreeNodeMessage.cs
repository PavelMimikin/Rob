using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.VendorTree;

namespace Models.Messages.VendorTree
{
	public class UnlockVendorTreeNodeMessage : Message
	{
		private readonly IPrimitiveData<VendorTreeNodeDescription> _node;

		public VendorTreeNodeDescription Node
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public UnlockVendorTreeNodeMessage(VendorTreeNodeDescription node)
		{
		}

		public UnlockVendorTreeNodeMessage()
		{
		}
	}
}
