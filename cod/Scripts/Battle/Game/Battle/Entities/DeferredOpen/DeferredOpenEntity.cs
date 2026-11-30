using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.BreachStateEntity;
using Models.Models.Container;
using Models.Models.PlotContainer;
using Models.Models.Shelving;
using Models.Models.StorageBox;

namespace Game.Battle.Entities.DeferredOpen
{
	public abstract class DeferredOpenEntity : IEquatable<DeferredOpenEntity>
	{
		public class Container : DeferredOpenEntity, IEquatable<Container>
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

			public ContainerModel Model { get; set; }

			public Container(ContainerModel Model)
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
			public static bool operator !=(Container left, Container right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Container left, Container right)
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
			public sealed override bool Equals(DeferredOpenEntity other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Container other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Container([System.Runtime.CompilerServices.Nullable(1)] Container original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ContainerModel Model)
			{
				Model = null;
			}
		}

		public class PlotContainer : DeferredOpenEntity, IEquatable<PlotContainer>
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

			public PlotContainerModel Model { get; set; }

			public PlotContainer(PlotContainerModel Model)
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
			public static bool operator !=(PlotContainer left, PlotContainer right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PlotContainer left, PlotContainer right)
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
			public sealed override bool Equals(DeferredOpenEntity other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PlotContainer other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PlotContainer([System.Runtime.CompilerServices.Nullable(1)] PlotContainer original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotContainerModel Model)
			{
				Model = null;
			}
		}

		public class Shelving : DeferredOpenEntity, IEquatable<Shelving>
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

			public ShelvingModel Model { get; set; }

			public Shelving(ShelvingModel Model)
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
			public static bool operator !=(Shelving left, Shelving right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Shelving left, Shelving right)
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
			public sealed override bool Equals(DeferredOpenEntity other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Shelving other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Shelving([System.Runtime.CompilerServices.Nullable(1)] Shelving original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ShelvingModel Model)
			{
				Model = null;
			}
		}

		public class StorageBox : DeferredOpenEntity, IEquatable<StorageBox>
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

			public StorageBoxModel Model { get; set; }

			public StorageBox(StorageBoxModel Model)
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
			public static bool operator !=(StorageBox left, StorageBox right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(StorageBox left, StorageBox right)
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
			public sealed override bool Equals(DeferredOpenEntity other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(StorageBox other)
			{
				return false;
			}

			[CompilerGenerated]
			protected StorageBox([System.Runtime.CompilerServices.Nullable(1)] StorageBox original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out StorageBoxModel Model)
			{
				Model = null;
			}
		}

		public class CarTrunk : DeferredOpenEntity, IEquatable<CarTrunk>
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

			public BreachStateEntityModel BreachModel { get; set; }

			public int EntityId { get; set; }

			public CarTrunk(BreachStateEntityModel BreachModel, int EntityId)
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
			public static bool operator !=(CarTrunk left, CarTrunk right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CarTrunk left, CarTrunk right)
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
			public sealed override bool Equals(DeferredOpenEntity other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CarTrunk other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CarTrunk([System.Runtime.CompilerServices.Nullable(1)] CarTrunk original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out BreachStateEntityModel BreachModel, out int EntityId)
			{
				BreachModel = null;
				EntityId = default(int);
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
		public static bool operator !=(DeferredOpenEntity left, DeferredOpenEntity right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(DeferredOpenEntity left, DeferredOpenEntity right)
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
		public virtual bool Equals(DeferredOpenEntity other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DeferredOpenEntity([System.Runtime.CompilerServices.Nullable(1)] DeferredOpenEntity original)
		{
		}

		protected DeferredOpenEntity()
		{
		}
	}
}
