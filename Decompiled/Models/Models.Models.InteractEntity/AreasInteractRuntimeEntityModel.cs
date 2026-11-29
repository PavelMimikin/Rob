using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Models.TransformModel;
using Models.Physics.PhysicsBodies;

namespace Models.Models.InteractEntity;

public record AreasInteractRuntimeEntityModel(IPositionModel PositionModel, ITransformModel Transform, HashSet<PhysicsBodyId> Bodies, IReadOnlyList<OBB> LocalInteractAreas) : IInteractEntityModel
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

	public ITransformModel Transform { get; set; }

	public HashSet<PhysicsBodyId> Bodies { get; set; }

	public IReadOnlyList<OBB> LocalInteractAreas { get; set; }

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
	public virtual bool Equals(AreasInteractRuntimeEntityModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected AreasInteractRuntimeEntityModel(AreasInteractRuntimeEntityModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IPositionModel PositionModel, out ITransformModel Transform, out HashSet<PhysicsBodyId> Bodies, out IReadOnlyList<OBB> LocalInteractAreas)
	{
		PositionModel = null;
		Transform = null;
		Bodies = null;
		LocalInteractAreas = null;
	}
}
