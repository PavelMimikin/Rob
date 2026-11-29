using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Car;
using Models.References.Helicopter;
using Models.References.Vehicle.Trunk;

namespace Game.Global.UI.Tooltip;

public abstract record VehicleCharacteristicTooltipData
{
	public record Vertical(int SeatCount, int MaxSeatCount, int CargoCount, int MaxCargoCount, int InventoryCellCount, int MaxInventoryCellCount, int CargoModulesCount, int InventoryModulesCount) : VehicleCharacteristicTooltipData(null)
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

		[CompilerGenerated]
		public virtual bool Equals(Vertical? other)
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
			SeatCount = default;
			MaxSeatCount = default;
			CargoCount = default;
			MaxCargoCount = default;
			InventoryCellCount = default;
			MaxInventoryCellCount = default;
			CargoModulesCount = default;
			InventoryModulesCount = default;
		}
	}

	public record Horizontal(int CargoCount, int InventoryCellCount) : VehicleCharacteristicTooltipData(null)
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

		[CompilerGenerated]
		public virtual bool Equals(Horizontal? other)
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
			CargoCount = default;
			InventoryCellCount = default;
		}
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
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

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(VehicleCharacteristicTooltipData? other)
	{
		return false;
	}
}
