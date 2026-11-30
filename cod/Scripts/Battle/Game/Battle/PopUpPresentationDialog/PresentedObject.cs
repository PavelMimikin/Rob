using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Builder;
using Models.References.Car;
using Models.References.Helicopter;

namespace Game.Battle.PopUpPresentationDialog
{
	public abstract class PresentedObject : IEquatable<PresentedObject>
	{
		public class Car : PresentedObject, IEquatable<Car>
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

			public CarDescription Description { get; set; }

			public Car(CarDescription Description, int EntityId)
				: base(0)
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
			public static bool operator !=(Car left, Car right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Car left, Car right)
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
			public sealed override bool Equals(PresentedObject other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Car other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Car([System.Runtime.CompilerServices.Nullable(1)] Car original)
				: base(0)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out CarDescription Description, out int EntityId)
			{
				Description = null;
				EntityId = default(int);
			}
		}

		public class Helicopter : PresentedObject, IEquatable<Helicopter>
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

			public HelicopterDescription Description { get; set; }

			public Helicopter(HelicopterDescription Description, int EntityId)
				: base(0)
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
			public static bool operator !=(Helicopter left, Helicopter right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Helicopter left, Helicopter right)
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
			public sealed override bool Equals(PresentedObject other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Helicopter other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Helicopter([System.Runtime.CompilerServices.Nullable(1)] Helicopter original)
				: base(0)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out HelicopterDescription Description, out int EntityId)
			{
				Description = null;
				EntityId = default(int);
			}
		}

		public class MainBuilding : PresentedObject, IEquatable<MainBuilding>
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

			public MainBuildingDescription Description { get; set; }

			public MainBuilding(MainBuildingDescription Description, int EntityId)
				: base(0)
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
			public static bool operator !=(MainBuilding left, MainBuilding right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuilding left, MainBuilding right)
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
			public sealed override bool Equals(PresentedObject other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuilding other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuilding([System.Runtime.CompilerServices.Nullable(1)] MainBuilding original)
				: base(0)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out MainBuildingDescription Description, out int EntityId)
			{
				Description = null;
				EntityId = default(int);
			}
		}

		public class Outbuilding : PresentedObject, IEquatable<Outbuilding>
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

			public OutbuildingDescription Description { get; set; }

			public Outbuilding(OutbuildingDescription Description, int EntityId)
				: base(0)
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
			public static bool operator !=(Outbuilding left, Outbuilding right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Outbuilding left, Outbuilding right)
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
			public sealed override bool Equals(PresentedObject other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Outbuilding other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Outbuilding([System.Runtime.CompilerServices.Nullable(1)] Outbuilding original)
				: base(0)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingDescription Description, out int EntityId)
			{
				Description = null;
				EntityId = default(int);
			}
		}

		public class CompoundWall : PresentedObject, IEquatable<CompoundWall>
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

			public CompoundWallDescription Description { get; set; }

			public CompoundWall(CompoundWallDescription Description, int EntityId)
				: base(0)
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
			public static bool operator !=(CompoundWall left, CompoundWall right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CompoundWall left, CompoundWall right)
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
			public sealed override bool Equals(PresentedObject other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CompoundWall other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CompoundWall([System.Runtime.CompilerServices.Nullable(1)] CompoundWall original)
				: base(0)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out CompoundWallDescription Description, out int EntityId)
			{
				Description = null;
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

		public int EntityId { get; set; }

		protected PresentedObject(int EntityId)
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
		public static bool operator !=(PresentedObject left, PresentedObject right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PresentedObject left, PresentedObject right)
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
		public virtual bool Equals(PresentedObject other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PresentedObject([System.Runtime.CompilerServices.Nullable(1)] PresentedObject original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId)
		{
			EntityId = default(int);
		}
	}
}
