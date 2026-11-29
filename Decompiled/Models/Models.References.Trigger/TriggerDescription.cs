using Models.Models.TriggerContext;
using References.Attributes;

namespace Models.References.Trigger;

[BinarySerializable]
public class TriggerDescription
{
	public TriggerEventDescription TriggerEvent { get; }

	public TriggerConditionDescription Condition { get; }

	public TriggerActionDescription Action { get; }

	public TriggerDescription(TriggerEventDescription triggerEvent, TriggerConditionDescription condition, TriggerActionDescription action)
	{
	}

	public LocationTriggerDescription Build(ITriggerContext context)
	{
		return null;
	}
}
