using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Car;
using Models.References.Helicopter;
using Models.References.Vehicle.Trunk;

namespace Game.Global.UI.Tooltip
{
	public abstract class VehicleCharacteristicTooltipData : IEquatable<VehicleCharacteristicTooltipData>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Vertical : VehicleCharacteristicTooltipData, IEquatable<Vertical>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public int SeatCount { get; set; }

			public int MaxSeatCount { get; set; }

			public int CargoCount { get; set; }

			public int MaxCargoCount { get; set; }

			public int InventoryCellCount { get; set; }

			public int MaxInventoryCellCount { get; set; }

			public int CargoModulesCount { get; set; }

			public int InventoryModulesCount { get; set; }

			public Vertical(int SeatCount, int MaxSeatCount, int CargoCount, int MaxCargoCount, int InventoryCellCount, int MaxInventoryCellCount, int CargoModulesCount, int InventoryModulesCount)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Vertical left, Vertical right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Vertical left, Vertical right)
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
			public sealed override bool Equals(VehicleCharacteristicTooltipData other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Vertical other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Vertical(Vertical original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int SeatCount, out int MaxSeatCount, out int CargoCount, out int MaxCargoCount, out int InventoryCellCount, out int MaxInventoryCellCount, out int CargoModulesCount, out int InventoryModulesCount)
			{
				SeatCount = default(int);
				MaxSeatCount = default(int);
				CargoCount = default(int);
				MaxCargoCount = default(int);
				InventoryCellCount = default(int);
				MaxInventoryCellCount = default(int);
				CargoModulesCount = default(int);
				InventoryModulesCount = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Horizontal : VehicleCharacteristicTooltipData, IEquatable<Horizontal>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public int CargoCount { get; set; }

			public int InventoryCellCount { get; set; }

			public Horizontal(int CargoCount, int InventoryCellCount)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Horizontal left, Horizontal right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Horizontal left, Horizontal right)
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
			public sealed override bool Equals(VehicleCharacteristicTooltipData other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Horizontal other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Horizontal(Horizontal original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int CargoCount, out int InventoryCellCount)
			{
				CargoCount = default(int);
				InventoryCellCount = default(int);
			}
		}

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

		public static Vertical GetVerticalFromCarSlot(CarSlotDescription car, VehicleTooltipOptions options = VehicleTooltipOptions.None)
		{
			return null;
		}

		public static Vertical GetVerticalFromCar(CarDescription car, VehicleTooltipOptions options = VehicleTooltipOptions.None)
		{
			return null;
		}

		public static Vertical GetVerticalFromHelicopterSlot(HelicopterSlotDescription helicopter, VehicleTooltipOptions options = VehicleTooltipOptions.None)
		{
			return null;
		}

		public static Vertical GetVerticalFromHelicopter(HelicopterDescription helicopter, VehicleTooltipOptions options = VehicleTooltipOptions.None)
		{
			return null;
		}

		private static Vertical CreateVertical(VehicleTrunkInventorySettingsDescription trunkDescription, int seatsCount, VehicleTooltipOptions options)
		{
			return null;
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
		public static bool operator !=(VehicleCharacteristicTooltipData left, VehicleCharacteristicTooltipData right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(VehicleCharacteristicTooltipData left, VehicleCharacteristicTooltipData right)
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
		public virtual bool Equals(VehicleCharacteristicTooltipData other)
		{
			return false;
		}

		[CompilerGenerated]
		protected VehicleCharacteristicTooltipData([System.Runtime.CompilerServices.Nullable(1)] VehicleCharacteristicTooltipData original)
		{
		}

		protected VehicleCharacteristicTooltipData()
		{
		}
	}
}
