using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.PositionModel;

namespace Game.Battle.Target;

public abstract record UnityRaycastTargetOptions
{
	public record ByEntity(int EntityId, RaycastTargetOptions Options) : UnityRaycastTargetOptions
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

		public override RaycastTargetOptions RaycastTargetOptions => default;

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
		public virtual bool Equals(ByEntity? other)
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
			EntityId = default;
			Options = default;
		}
	}

	public record ByDistance : UnityRaycastTargetOptions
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

		public float Distance { get; set; }

		public float SqrDistance { get; set; }

		public IPositionModel PositionModel { get; set; }

		public RaycastTargetOptions Options { get; set; }

		public override RaycastTargetOptions RaycastTargetOptions => default;

		public ByDistance(float Distance, float SqrDistance, IPositionModel PositionModel, RaycastTargetOptions Options)
		{
		}

		public ByDistance(float Distance, IPositionModel PositionModel, RaycastTargetOptions Options)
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

		[CompilerGenerated]
		public virtual bool Equals(ByDistance? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ByDistance(ByDistance original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out float Distance, out float SqrDistance, out IPositionModel PositionModel, out RaycastTargetOptions Options)
		{
			Distance = default;
			SqrDistance = default;
			PositionModel = null;
			Options = default;
		}
	}

	public record ByEntityHit : UnityRaycastTargetOptions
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

		public override RaycastTargetOptions RaycastTargetOptions => default;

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

		[CompilerGenerated]
		public virtual bool Equals(ByEntityHit? other)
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
			EntityId = default;
			HitDistance = default;
			HitSqrDistance = default;
			Options = default;
		}
	}

	public record Composite(params UnityRaycastTargetOptions[] Options) : UnityRaycastTargetOptions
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

		public UnityRaycastTargetOptions[] Options { get; set; }

		public override RaycastTargetOptions RaycastTargetOptions => default;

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
		public virtual bool Equals(Composite? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Composite(Composite original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out UnityRaycastTargetOptions[] Options)
		{
			Options = null;
		}
	}

	public record Dynamic(Func<UnityRaycastTargetOptions> OptionAction) : UnityRaycastTargetOptions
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

		public Func<UnityRaycastTargetOptions> OptionAction { get; set; }

		public override RaycastTargetOptions RaycastTargetOptions => default;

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
		public virtual bool Equals(Dynamic? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Dynamic(Dynamic original)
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
	public virtual bool Equals(UnityRaycastTargetOptions? other)
	{
		return false;
	}
}
