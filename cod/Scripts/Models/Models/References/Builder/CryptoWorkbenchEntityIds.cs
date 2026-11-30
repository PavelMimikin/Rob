using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CryptoFarm;

namespace Models.References.Builder
{
	public class CryptoWorkbenchEntityIds : IEquatable<CryptoWorkbenchEntityIds>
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

		public int PublicModelEntityId { get; set; }

		public int PrivateModelEntityId { get; set; }

		public IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, int> VideoCardSlotsEntityIds { get; set; }

		public IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, int> CoolingSlotsEntityIds { get; set; }

		public IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds { get; set; }

		public CryptoWorkbenchEntityIds(int PublicModelEntityId, int PrivateModelEntityId, IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, int> VideoCardSlotsEntityIds, IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, int> CoolingSlotsEntityIds, IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds)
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
		public static bool operator !=(CryptoWorkbenchEntityIds left, CryptoWorkbenchEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CryptoWorkbenchEntityIds left, CryptoWorkbenchEntityIds right)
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
		public virtual bool Equals(CryptoWorkbenchEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CryptoWorkbenchEntityIds([System.Runtime.CompilerServices.Nullable(1)] CryptoWorkbenchEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int PublicModelEntityId, out int PrivateModelEntityId, out IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, int> VideoCardSlotsEntityIds, out IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, int> CoolingSlotsEntityIds, out IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds)
		{
			PublicModelEntityId = default(int);
			PrivateModelEntityId = default(int);
			VideoCardSlotsEntityIds = null;
			CoolingSlotsEntityIds = null;
			SpeedupSlotsEntityIds = null;
		}
	}
}
