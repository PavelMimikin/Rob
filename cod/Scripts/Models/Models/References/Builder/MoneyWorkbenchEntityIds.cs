using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.MoneyWorkbench;

namespace Models.References.Builder
{
	public class MoneyWorkbenchEntityIds : IEquatable<MoneyWorkbenchEntityIds>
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

		public int ModelEntityId { get; set; }

		public IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, int> UpgradeSpeedupSlotEntityIds { get; set; }

		public MoneyWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, int> UpgradeSpeedupSlotEntityIds)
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
		public static bool operator !=(MoneyWorkbenchEntityIds left, MoneyWorkbenchEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(MoneyWorkbenchEntityIds left, MoneyWorkbenchEntityIds right)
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
		public virtual bool Equals(MoneyWorkbenchEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MoneyWorkbenchEntityIds([System.Runtime.CompilerServices.Nullable(1)] MoneyWorkbenchEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, int> UpgradeSpeedupSlotEntityIds)
		{
			ModelEntityId = default(int);
			UpgradeSpeedupSlotEntityIds = null;
		}
	}
}
