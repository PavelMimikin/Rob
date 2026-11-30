using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.Builder
{
	public class GarageEntityIds<TPlotVehicleSlotDescription> : IEquatable<GarageEntityIds<TPlotVehicleSlotDescription>>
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

		public int GarageId { get; set; }

		public IReadOnlyDictionary<TPlotVehicleSlotDescription, int> SlotIds { get; set; }

		public GarageEntityIds(int GarageId, IReadOnlyDictionary<TPlotVehicleSlotDescription, int> SlotIds)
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

		[CompilerGenerated]
		public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] GarageEntityIds<TPlotVehicleSlotDescription> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] GarageEntityIds<TPlotVehicleSlotDescription> right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] GarageEntityIds<TPlotVehicleSlotDescription> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] GarageEntityIds<TPlotVehicleSlotDescription> right)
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

		[CompilerGenerated]
		public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] GarageEntityIds<TPlotVehicleSlotDescription> other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GarageEntityIds([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] GarageEntityIds<TPlotVehicleSlotDescription> original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int GarageId, out IReadOnlyDictionary<TPlotVehicleSlotDescription, int> SlotIds)
		{
			GarageId = default(int);
			SlotIds = null;
		}
	}
}
