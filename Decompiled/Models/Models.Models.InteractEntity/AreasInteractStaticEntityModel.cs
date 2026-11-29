using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Physics.PhysicsBodies;

namespace Models.Models.InteractEntity;

public record AreasInteractStaticEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, IReadOnlyList<OBB> InteractAreas) : IInteractEntityModel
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

	public IReadOnlyList<OBB> InteractAreas { get; set; }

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
	public virtual bool Equals(AreasInteractStaticEntityModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected AreasInteractStaticEntityModel(AreasInteractStaticEntityModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IPositionModel PositionModel, out HashSet<PhysicsBodyId> Bodies, out IReadOnlyList<OBB> InteractAreas)
	{
		PositionModel = null;
		Bodies = null;
		InteractAreas = null;
	}
}
