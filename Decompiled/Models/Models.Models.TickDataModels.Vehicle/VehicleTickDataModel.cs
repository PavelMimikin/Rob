using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Models.TickDataModels.Vehicle;

public record VehicleTickDataModel(VehicleTransformTickDataModel TransformTickData, VehicleLinksTickDataModel LinksTickData, VehicleSleepTickDataModel SleepTickData, VehicleWaterTickDataModel WaterTickData, VehicleEngineTickDataModel EngineTickData)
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

	public VehicleTransformTickDataModel TransformTickData { get; set; }

	public VehicleLinksTickDataModel LinksTickData { get; set; }

	public VehicleSleepTickDataModel SleepTickData { get; set; }

	public VehicleWaterTickDataModel WaterTickData { get; set; }

	public VehicleEngineTickDataModel EngineTickData { get; set; }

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
	public virtual bool Equals(VehicleTickDataModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected VehicleTickDataModel(VehicleTickDataModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out VehicleTransformTickDataModel TransformTickData, out VehicleLinksTickDataModel LinksTickData, out VehicleSleepTickDataModel SleepTickData, out VehicleWaterTickDataModel WaterTickData, out VehicleEngineTickDataModel EngineTickData)
	{
		TransformTickData = null;
		LinksTickData = null;
		SleepTickData = null;
		WaterTickData = null;
		EngineTickData = null;
	}
}
