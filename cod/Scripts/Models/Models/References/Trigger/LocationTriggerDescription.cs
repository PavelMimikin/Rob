using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.Triggers;

namespace Models.References.Trigger
{
	public class LocationTriggerDescription : IEquatable<LocationTriggerDescription>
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

		public TriggerEvent Event { get; set; }

		public TriggerCondition Condition { get; set; }

		public TriggerAction Action { get; set; }

		public LocationTriggerDescription(TriggerEvent Event, TriggerCondition Condition, TriggerAction Action)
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
		public static bool operator !=(LocationTriggerDescription left, LocationTriggerDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationTriggerDescription left, LocationTriggerDescription right)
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
		public virtual bool Equals(LocationTriggerDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationTriggerDescription([System.Runtime.CompilerServices.Nullable(1)] LocationTriggerDescription original)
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
}
