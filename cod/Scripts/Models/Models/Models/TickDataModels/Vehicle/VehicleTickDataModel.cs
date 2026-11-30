using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Models.TickDataModels.Vehicle
{
	public class VehicleTickDataModel : IEquatable<VehicleTickDataModel>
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

		public VehicleTransformTickDataModel TransformTickData { get; set; }

		public VehicleLinksTickDataModel LinksTickData { get; set; }

		public VehicleSleepTickDataModel SleepTickData { get; set; }

		public VehicleWaterTickDataModel WaterTickData { get; set; }

		public VehicleEngineTickDataModel EngineTickData { get; set; }

		public VehicleTickDataModel(VehicleTransformTickDataModel TransformTickData, VehicleLinksTickDataModel LinksTickData, VehicleSleepTickDataModel SleepTickData, VehicleWaterTickDataModel WaterTickData, VehicleEngineTickDataModel EngineTickData)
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
		public static bool operator !=(VehicleTickDataModel left, VehicleTickDataModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(VehicleTickDataModel left, VehicleTickDataModel right)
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
		public virtual bool Equals(VehicleTickDataModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected VehicleTickDataModel([System.Runtime.CompilerServices.Nullable(1)] VehicleTickDataModel original)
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
}
