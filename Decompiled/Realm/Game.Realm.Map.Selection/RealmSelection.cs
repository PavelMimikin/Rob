using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;
using Models.References.Location;
using Models.References.Realm;
using Models.References.SettlementBuilding;
using UnityEngine;

namespace Game.Realm.Map.Selection;

public abstract record RealmSelection
{
	public record Sector(SectorDescription SectorDescription) : RealmSelection(null)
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

		public SectorDescription SectorDescription { get; set; }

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
		public virtual bool Equals(Sector? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Sector(Sector original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription SectorDescription)
		{
			SectorDescription = null;
		}
	}

	public record SectorCenter(SectorDescription SectorDescription) : RealmSelection(null)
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

		public SectorDescription SectorDescription { get; set; }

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
		public virtual bool Equals(SectorCenter? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SectorCenter(SectorCenter original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription SectorDescription)
		{
			SectorDescription = null;
		}
	}

	public record Settlement(SectorDescription SectorDescription, SettlementDescription Description) : RealmSelection(null)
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

		public SectorDescription SectorDescription { get; set; }

		public SettlementDescription Description { get; set; }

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
		public virtual bool Equals(Settlement? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Settlement(Settlement original)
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

	public record Location(LocationDescription Description) : RealmSelection(null)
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

		public LocationDescription Description { get; set; }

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
		public virtual bool Equals(Location? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Location(Location original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocationDescription Description)
		{
			Description = null;
		}
	}

	public record Building(SettlementBuildingDescription Description, SectorDescription SectorDescription, Vector2Int Coords) : RealmSelection(null)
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

		public SettlementBuildingDescription Description { get; set; }

		public SectorDescription SectorDescription { get; set; }

		public Vector2Int Coords
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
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

		[CompilerGenerated]
		public virtual bool Equals(Building? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Building(Building original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out SettlementBuildingDescription Description, out SectorDescription SectorDescription, out Vector2Int Coords)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Description = null;
			SectorDescription = null;
			Coords = default;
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

	public bool IsRobberyLocation => false;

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
	public virtual bool Equals(RealmSelection? other)
	{
		return false;
	}
}
