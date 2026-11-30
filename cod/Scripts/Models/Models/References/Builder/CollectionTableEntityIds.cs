using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Collection;

namespace Models.References.Builder
{
	public class CollectionTableEntityIds : IEquatable<CollectionTableEntityIds>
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

		public int RewardEntityId { get; set; }

		public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, int> UpgradeSlotsEntityIds { get; set; }

		public CollectionTableEntityIds(int ModelEntityId, int RewardEntityId, IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, int> UpgradeSlotsEntityIds)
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
		public static bool operator !=(CollectionTableEntityIds left, CollectionTableEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CollectionTableEntityIds left, CollectionTableEntityIds right)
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
		public virtual bool Equals(CollectionTableEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CollectionTableEntityIds([System.Runtime.CompilerServices.Nullable(1)] CollectionTableEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, out int RewardEntityId, out IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, int> UpgradeSlotsEntityIds)
		{
			ModelEntityId = default(int);
			RewardEntityId = default(int);
			UpgradeSlotsEntityIds = null;
		}
	}
}
