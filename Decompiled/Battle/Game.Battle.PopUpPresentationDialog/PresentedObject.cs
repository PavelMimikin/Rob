using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Builder;
using Models.References.Car;
using Models.References.Helicopter;

namespace Game.Battle.PopUpPresentationDialog;

public abstract record PresentedObject(int EntityId)
{
	public record Car(CarDescription Description, int EntityId) : PresentedObject(0)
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

		public CarDescription Description { get; set; }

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
		public virtual bool Equals(Car? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Car(Car original)
			: base(0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CarDescription Description, out int EntityId)
		{
			Description = null;
			EntityId = default;
		}
	}

	public record Helicopter(HelicopterDescription Description, int EntityId) : PresentedObject(0)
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

		public HelicopterDescription Description { get; set; }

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
		public virtual bool Equals(Helicopter? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Helicopter(Helicopter original)
			: base(0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out HelicopterDescription Description, out int EntityId)
		{
			Description = null;
			EntityId = default;
		}
	}

	public record MainBuilding(MainBuildingDescription Description, int EntityId) : PresentedObject(0)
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

		public MainBuildingDescription Description { get; set; }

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
		public virtual bool Equals(MainBuilding? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuilding(MainBuilding original)
			: base(0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out MainBuildingDescription Description, out int EntityId)
		{
			Description = null;
			EntityId = default;
		}
	}

	public record Outbuilding(OutbuildingDescription Description, int EntityId) : PresentedObject(0)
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

		public OutbuildingDescription Description { get; set; }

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
		public virtual bool Equals(Outbuilding? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Outbuilding(Outbuilding original)
			: base(0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingDescription Description, out int EntityId)
		{
			Description = null;
			EntityId = default;
		}
	}

	public record CompoundWall(CompoundWallDescription Description, int EntityId) : PresentedObject(0)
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

		public CompoundWallDescription Description { get; set; }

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
		public virtual bool Equals(CompoundWall? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CompoundWall(CompoundWall original)
			: base(0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CompoundWallDescription Description, out int EntityId)
		{
			Description = null;
			EntityId = default;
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

	public int EntityId { get; set; }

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
	public virtual bool Equals(PresentedObject? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected PresentedObject(PresentedObject original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int EntityId)
	{
		EntityId = default;
	}
}
