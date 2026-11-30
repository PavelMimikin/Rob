using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;
using Models.References.Location;
using Models.References.Realm;
using Models.References.SettlementBuilding;
using UnityEngine;

namespace Game.Realm.Map.Selection
{
	public abstract class RealmSelection : IEquatable<RealmSelection>
	{
		public class Sector : RealmSelection, IEquatable<Sector>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public SectorDescription SectorDescription { get; set; }

			public Sector(SectorDescription SectorDescription)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Sector left, Sector right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Sector left, Sector right)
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
			public sealed override bool Equals(RealmSelection other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Sector other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Sector([System.Runtime.CompilerServices.Nullable(1)] Sector original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription SectorDescription)
			{
				SectorDescription = null;
			}
		}

		public class SectorCenter : RealmSelection, IEquatable<SectorCenter>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public SectorDescription SectorDescription { get; set; }

			public SectorCenter(SectorDescription SectorDescription)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(SectorCenter left, SectorCenter right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SectorCenter left, SectorCenter right)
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
			public sealed override bool Equals(RealmSelection other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SectorCenter other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SectorCenter([System.Runtime.CompilerServices.Nullable(1)] SectorCenter original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription SectorDescription)
			{
				SectorDescription = null;
			}
		}

		public class Settlement : RealmSelection, IEquatable<Settlement>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public SectorDescription SectorDescription { get; set; }

			public SettlementDescription Description { get; set; }

			public Settlement(SectorDescription SectorDescription, SettlementDescription Description)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Settlement left, Settlement right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Settlement left, Settlement right)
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
			public sealed override bool Equals(RealmSelection other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Settlement other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Settlement([System.Runtime.CompilerServices.Nullable(1)] Settlement original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription SectorDescription, out SettlementDescription Description)
			{
				SectorDescription = null;
				Description = null;
			}
		}

		public class Location : RealmSelection, IEquatable<Location>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocationDescription Description { get; set; }

			public Location(LocationDescription Description)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Location left, Location right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Location left, Location right)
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
			public sealed override bool Equals(RealmSelection other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Location other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Location([System.Runtime.CompilerServices.Nullable(1)] Location original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocationDescription Description)
			{
				Description = null;
			}
		}

		public class Building : RealmSelection, IEquatable<Building>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public SettlementBuildingDescription Description { get; set; }

			public SectorDescription SectorDescription { get; set; }

			public Vector2Int Coords { get; set; }

			public Building(SettlementBuildingDescription Description, SectorDescription SectorDescription, Vector2Int Coords)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Building left, Building right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Building left, Building right)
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
			public sealed override bool Equals(RealmSelection other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Building other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Building([System.Runtime.CompilerServices.Nullable(1)] Building original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out SettlementBuildingDescription Description, out SectorDescription SectorDescription, out Vector2Int Coords)
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				Description = null;
				SectorDescription = null;
				Coords = default(Vector2Int);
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

		public bool IsRobberyLocation
		{
			get
			{
				return false;
			}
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
		public static bool operator !=(RealmSelection left, RealmSelection right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(RealmSelection left, RealmSelection right)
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
		public virtual bool Equals(RealmSelection other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RealmSelection([System.Runtime.CompilerServices.Nullable(1)] RealmSelection original)
		{
		}

		protected RealmSelection()
		{
		}
	}
}
