using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.BreachStateEntity;
using Models.Models.Container;
using Models.Models.PlotContainer;
using Models.Models.Shelving;
using Models.Models.StorageBox;

namespace Game.Battle.Entities.DeferredOpen;

public abstract record DeferredOpenEntity
{
	public record Container(ContainerModel Model) : DeferredOpenEntity(null)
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

		public ContainerModel Model { get; set; }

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
		public virtual bool Equals(Container? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Container(Container original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ContainerModel Model)
		{
			Model = null;
		}
	}

	public record PlotContainer(PlotContainerModel Model) : DeferredOpenEntity(null)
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

		public PlotContainerModel Model { get; set; }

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
		public virtual bool Equals(PlotContainer? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PlotContainer(PlotContainer original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotContainerModel Model)
		{
			Model = null;
		}
	}

	public record Shelving(ShelvingModel Model) : DeferredOpenEntity(null)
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

		public ShelvingModel Model { get; set; }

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
		public virtual bool Equals(Shelving? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Shelving(Shelving original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ShelvingModel Model)
		{
			Model = null;
		}
	}

	public record StorageBox(StorageBoxModel Model) : DeferredOpenEntity(null)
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

		public StorageBoxModel Model { get; set; }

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
		public virtual bool Equals(StorageBox? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StorageBox(StorageBox original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out StorageBoxModel Model)
		{
			Model = null;
		}
	}

	public record CarTrunk(BreachStateEntityModel BreachModel, int EntityId) : DeferredOpenEntity(null)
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

		public BreachStateEntityModel BreachModel { get; set; }

		public int EntityId { get; set; }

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
		public virtual bool Equals(CarTrunk? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CarTrunk(CarTrunk original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out BreachStateEntityModel BreachModel, out int EntityId)
		{
			BreachModel = null;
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

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(DeferredOpenEntity? other)
	{
		return false;
	}
}
