using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Data.Mail
{
	public class MailAttachmentItemData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<InventoryItemDescription> _003CItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClaimedAmount_003Ek__BackingField;

		public IPrimitiveData<InventoryItemDescription> Item
		{
			[CompilerGenerated]
			get
			{
				return _003CItem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Amount
		{
			[CompilerGenerated]
			get
			{
				return _003CAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClaimedAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedAmount_003Ek__BackingField;
			}
		}
	}
}
