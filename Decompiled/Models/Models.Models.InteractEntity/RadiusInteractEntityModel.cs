using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.PositionModel;
using Models.Physics.PhysicsBodies;

namespace Models.Models.InteractEntity;

public record RadiusInteractEntityModel : IInteractEntityModel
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

	public IPositionModel PositionModel { get; set; }

	public HashSet<PhysicsBodyId> Bodies { get; set; }

	public float InteractMaxDistance { get; set; }

	public float InteractMaxSqrDistance { get; set; }

	public RadiusInteractEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, float InteractMaxDistance, float InteractMaxSqrDistance)
	{
	}

	public RadiusInteractEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, float InteractMaxDistance)
	{
	}

	public Vector3 GetPosition()
	{
		return default;
	}

	public bool CheckInteractArea(Vector3 position)
	{
		return false;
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

	[CompilerGenerated]
	public virtual bool Equals(RadiusInteractEntityModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected RadiusInteractEntityModel(RadiusInteractEntityModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IPositionModel PositionModel, out HashSet<PhysicsBodyId> Bodies, out float InteractMaxDistance, out float InteractMaxSqrDistance)
	{
		PositionModel = null;
		Bodies = null;
		InteractMaxDistance = default;
		InteractMaxSqrDistance = default;
	}
}
