using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Location.LocationVehiclesSpawnPoints
{
	[BinarySerializable]
	public class LocationVehicleSpawnDescription : IEquatable<LocationVehicleSpawnDescription>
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

		public IReadOnlyList<LocationVehicleSpawnPointDescription> Points { get; set; }

		public LocationVehicleSpawnDescription(IReadOnlyList<LocationVehicleSpawnPointDescription> Points)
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
		public static bool operator !=(LocationVehicleSpawnDescription left, LocationVehicleSpawnDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationVehicleSpawnDescription left, LocationVehicleSpawnDescription right)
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
		public virtual bool Equals(LocationVehicleSpawnDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationVehicleSpawnDescription([System.Runtime.CompilerServices.Nullable(1)] LocationVehicleSpawnDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyList<LocationVehicleSpawnPointDescription> Points)
		{
			Points = null;
		}
	}
}
