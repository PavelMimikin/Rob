using System.Runtime.CompilerServices;
using Models.References;

namespace Models.Messages.Mail
{
	[IsReadOnly]
	public struct MailClaimItemAttachmentCommand
	{
		[CompilerGenerated]
		private readonly bool _003CIsCash_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CItemIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryTakeCommandTypeDescription _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSlotIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCount_003Ek__BackingField;

		public bool IsCash
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCash_003Ek__BackingField;
			}
		}

		public int ItemIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CItemIndex_003Ek__BackingField;
			}
		}

		public InventoryTakeCommandTypeDescription Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public int SlotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotIndex_003Ek__BackingField;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _003CCount_003Ek__BackingField;
			}
		}

		public MailClaimItemAttachmentCommand(bool isCash, int itemIndex, InventoryTakeCommandTypeDescription type, int slotIndex, int count)
		{
			_003CIsCash_003Ek__BackingField = false;
			_003CItemIndex_003Ek__BackingField = 0;
			_003CType_003Ek__BackingField = null;
			_003CSlotIndex_003Ek__BackingField = 0;
			_003CCount_003Ek__BackingField = 0;
		}
	}
}
