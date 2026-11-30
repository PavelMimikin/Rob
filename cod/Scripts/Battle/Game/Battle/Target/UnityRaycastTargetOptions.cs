using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.PositionModel;

namespace Game.Battle.Target
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class UnityRaycastTargetOptions : IEquatable<UnityRaycastTargetOptions>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class ByEntity : UnityRaycastTargetOptions, IEquatable<ByEntity>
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

			public int EntityId { get; set; }

			public RaycastTargetOptions Options { get; set; }

			public override RaycastTargetOptions RaycastTargetOptions
			{
				get
				{
					return default(RaycastTargetOptions);
				}
			}

			public ByEntity(int EntityId, RaycastTargetOptions Options)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ByEntity left, ByEntity right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ByEntity left, ByEntity right)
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
			public sealed override bool Equals(UnityRaycastTargetOptions other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ByEntity other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ByEntity(ByEntity original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out RaycastTargetOptions Options)
			{
				EntityId = default(int);
				Options = default(RaycastTargetOptions);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class ByDistance : UnityRaycastTargetOptions, IEquatable<ByDistance>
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

			public float Distance { get; set; }

			public float SqrDistance { get; set; }

			public IPositionModel PositionModel { get; set; }

			public RaycastTargetOptions Options { get; set; }

			public override RaycastTargetOptions RaycastTargetOptions
			{
				get
				{
					return default(RaycastTargetOptions);
				}
			}

			public ByDistance(float Distance, float SqrDistance, IPositionModel PositionModel, RaycastTargetOptions Options)
			{
			}

			public ByDistance(float Distance, IPositionModel PositionModel, RaycastTargetOptions Options)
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
			public static bool operator !=(ByDistance left, ByDistance right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ByDistance left, ByDistance right)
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
			public sealed override bool Equals(UnityRaycastTargetOptions other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ByDistance other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ByDistance([System.Runtime.CompilerServices.Nullable(1)] ByDistance original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out float Distance, out float SqrDistance, out IPositionModel PositionModel, out RaycastTargetOptions Options)
			{
				Distance = default(float);
				SqrDistance = default(float);
				PositionModel = null;
				Options = default(RaycastTargetOptions);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ByEntityHit : UnityRaycastTargetOptions, IEquatable<ByEntityHit>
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

			public int EntityId { get; set; }

			public float HitDistance { get; set; }

			public float HitSqrDistance { get; set; }

			public RaycastTargetOptions Options { get; set; }

			public override RaycastTargetOptions RaycastTargetOptions
			{
				get
				{
					return default(RaycastTargetOptions);
				}
			}

			public ByEntityHit(int EntityId, float HitDistance, float HitSqrDistance, RaycastTargetOptions Options)
			{
			}

			public ByEntityHit(int EntityId, float HitDistance, RaycastTargetOptions Options)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ByEntityHit left, ByEntityHit right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ByEntityHit left, ByEntityHit right)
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
			public sealed override bool Equals(UnityRaycastTargetOptions other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ByEntityHit other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ByEntityHit(ByEntityHit original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out float HitDistance, out float HitSqrDistance, out RaycastTargetOptions Options)
			{
				EntityId = default(int);
				HitDistance = default(float);
				HitSqrDistance = default(float);
				Options = default(RaycastTargetOptions);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Composite : UnityRaycastTargetOptions, IEquatable<Composite>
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

			public UnityRaycastTargetOptions[] Options { get; set; }

			public override RaycastTargetOptions RaycastTargetOptions
			{
				get
				{
					return default(RaycastTargetOptions);
				}
			}

			public Composite(params UnityRaycastTargetOptions[] Options)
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
			public static bool operator !=(Composite left, Composite right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Composite left, Composite right)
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
			public sealed override bool Equals(UnityRaycastTargetOptions other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Composite other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Composite([System.Runtime.CompilerServices.Nullable(1)] Composite original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out UnityRaycastTargetOptions[] Options)
			{
				Options = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Dynamic : UnityRaycastTargetOptions, IEquatable<Dynamic>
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

			public Func<UnityRaycastTargetOptions> OptionAction { get; set; }

			public override RaycastTargetOptions RaycastTargetOptions
			{
				get
				{
					return default(RaycastTargetOptions);
				}
			}

			public Dynamic(Func<UnityRaycastTargetOptions> OptionAction)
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
			public static bool operator !=(Dynamic left, Dynamic right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Dynamic left, Dynamic right)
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
			public sealed override bool Equals(UnityRaycastTargetOptions other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Dynamic other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Dynamic([System.Runtime.CompilerServices.Nullable(1)] Dynamic original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out Func<UnityRaycastTargetOptions> OptionAction)
			{
				OptionAction = null;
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

		public abstract RaycastTargetOptions RaycastTargetOptions { get; }

		protected UnityRaycastTargetOptions()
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
		public static bool operator !=(UnityRaycastTargetOptions left, UnityRaycastTargetOptions right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(UnityRaycastTargetOptions left, UnityRaycastTargetOptions right)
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
		public virtual bool Equals(UnityRaycastTargetOptions other)
		{
			return false;
		}

		[CompilerGenerated]
		protected UnityRaycastTargetOptions(UnityRaycastTargetOptions original)
		{
		}
	}
}
