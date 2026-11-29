using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.PrimitiveModel;
using Models.References.Container;
using Models.References.Inventory;
using Models.References.SecurityAlarm;

namespace Models.Models.UnlockEntity;

public record UnlockEntityModel(IPrimitiveModel<UnlockStateDescription> UnlockState, long UnlockTime, InventoryItemDescription RequirementItem, InventoryItemDescription LockpickItem, LocationSecurityAlarmDescription SecurityAlarmDescription)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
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

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(UnlockEntityModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected UnlockEntityModel(UnlockEntityModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IPrimitiveModel<UnlockStateDescription> UnlockState, out long UnlockTime, out InventoryItemDescription RequirementItem, out InventoryItemDescription LockpickItem, out LocationSecurityAlarmDescription SecurityAlarmDescription)
	{
		UnlockState = null;
		UnlockTime = default;
		RequirementItem = null;
		LockpickItem = null;
		SecurityAlarmDescription = null;
	}
}
