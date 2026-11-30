using System.Runtime.CompilerServices;
using Models.References.Inventory;

namespace Game.Battle.Inputs
{
	public class QuickSlotsInputModel
	{
		[CompilerGenerated]
		private readonly InputModel _003CWeaponSlot0_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CWeaponSlot1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CPocketSlot0_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CPocketSlot1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CPocketSlot2_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CPocketSlot3_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CToggleSlot_003Ek__BackingField;

		public InputModel WeaponSlot0
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSlot0_003Ek__BackingField;
			}
		}

		public InputModel WeaponSlot1
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSlot1_003Ek__BackingField;
			}
		}

		public InputModel PocketSlot0
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketSlot0_003Ek__BackingField;
			}
		}

		public InputModel PocketSlot1
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketSlot1_003Ek__BackingField;
			}
		}

		public InputModel PocketSlot2
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketSlot2_003Ek__BackingField;
			}
		}

		public InputModel PocketSlot3
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketSlot3_003Ek__BackingField;
			}
		}

		public InputModel ToggleSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CToggleSlot_003Ek__BackingField;
			}
		}

		public QuickSlotDescription AutoSelectedQuickSlot { get; set; }
	}
}
