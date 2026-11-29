using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.Triggers;

namespace Models.References.Trigger;

public record LocationTriggerDescription(TriggerEvent Event, TriggerCondition Condition, TriggerAction Action)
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

	public TriggerEvent Event { get; set; }

	public TriggerCondition Condition { get; set; }

	public TriggerAction Action { get; set; }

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
	public virtual bool Equals(LocationTriggerDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationTriggerDescription(LocationTriggerDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out TriggerEvent Event, out TriggerCondition Condition, out TriggerAction Action)
	{
		Event = null;
		Condition = null;
		Action = null;
	}
}
