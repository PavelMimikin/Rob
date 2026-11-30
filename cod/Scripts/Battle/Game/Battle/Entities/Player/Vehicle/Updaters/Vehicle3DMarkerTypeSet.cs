using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Battle.Map;

namespace Game.Battle.Entities.Player.Vehicle.Updaters
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Vehicle3DMarkerTypeSet : IEquatable<Vehicle3DMarkerTypeSet>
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

		public MapMarkerType Own { get; set; }

		public MapMarkerType Party { get; set; }

		public MapMarkerType Clan { get; set; }

		public Vehicle3DMarkerTypeSet(MapMarkerType Own, MapMarkerType Party, MapMarkerType Clan)
		{
		}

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

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(Vehicle3DMarkerTypeSet left, Vehicle3DMarkerTypeSet right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(Vehicle3DMarkerTypeSet left, Vehicle3DMarkerTypeSet right)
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
		public virtual bool Equals(Vehicle3DMarkerTypeSet other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Vehicle3DMarkerTypeSet(Vehicle3DMarkerTypeSet original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out MapMarkerType Own, out MapMarkerType Party, out MapMarkerType Clan)
		{
			Own = default(MapMarkerType);
			Party = default(MapMarkerType);
			Clan = default(MapMarkerType);
		}
	}
}
