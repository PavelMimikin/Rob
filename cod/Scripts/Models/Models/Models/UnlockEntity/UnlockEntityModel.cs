using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.PrimitiveModel;
using Models.References.Container;
using Models.References.Inventory;
using Models.References.SecurityAlarm;

namespace Models.Models.UnlockEntity
{
	public class UnlockEntityModel : IEquatable<UnlockEntityModel>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IPrimitiveModel<UnlockStateDescription> UnlockState { get; set; }

		public long UnlockTime { get; set; }

		public InventoryItemDescription RequirementItem { get; set; }

		public InventoryItemDescription LockpickItem { get; set; }

		public LocationSecurityAlarmDescription SecurityAlarmDescription { get; set; }

		public UnlockEntityModel(IPrimitiveModel<UnlockStateDescription> UnlockState, long UnlockTime, InventoryItemDescription RequirementItem, InventoryItemDescription LockpickItem, LocationSecurityAlarmDescription SecurityAlarmDescription)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(UnlockEntityModel left, UnlockEntityModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(UnlockEntityModel left, UnlockEntityModel right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(UnlockEntityModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected UnlockEntityModel([System.Runtime.CompilerServices.Nullable(1)] UnlockEntityModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IPrimitiveModel<UnlockStateDescription> UnlockState, out long UnlockTime, out InventoryItemDescription RequirementItem, out InventoryItemDescription LockpickItem, out LocationSecurityAlarmDescription SecurityAlarmDescription)
		{
			UnlockState = null;
			UnlockTime = default(long);
			RequirementItem = null;
			LockpickItem = null;
			SecurityAlarmDescription = null;
		}
	}
}
