using System.Runtime.CompilerServices;
using Models.Models.TriggerContext;
using References.Attributes;

namespace Models.References.Trigger
{
	[BinarySerializable]
	public class TriggerDescription
	{
		[CompilerGenerated]
		private readonly TriggerEventDescription _003CTriggerEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TriggerConditionDescription _003CCondition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TriggerActionDescription _003CAction_003Ek__BackingField;

		public TriggerEventDescription TriggerEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CTriggerEvent_003Ek__BackingField;
			}
		}

		public TriggerConditionDescription Condition
		{
			[CompilerGenerated]
			get
			{
				return _003CCondition_003Ek__BackingField;
			}
		}

		public TriggerActionDescription Action
		{
			[CompilerGenerated]
			get
			{
				return _003CAction_003Ek__BackingField;
			}
		}

		public TriggerDescription(TriggerEventDescription triggerEvent, TriggerConditionDescription condition, TriggerActionDescription action)
		{
		}

		public LocationTriggerDescription Build(ITriggerContext context)
		{
			return null;
		}
	}
}
