using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Builder;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.References.PlotContainers;

public record LocationPlotContainerDescription(int Index, PlotContainerEntityIds EntityIds, PlotContainerDescription Description, PlotContainerContextDescription Context, CollidersDescription Colliders, Vector3 InteractPoint, InteractDescription InteractDescription, Vector3 Position, Quaternion Orientation)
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

	public int Index { get; set; }

	public PlotContainerEntityIds EntityIds { get; set; }

	public PlotContainerDescription Description { get; set; }

	public PlotContainerContextDescription Context { get; set; }

	public CollidersDescription Colliders { get; set; }

	public Vector3 InteractPoint { get; set; }

	public InteractDescription InteractDescription { get; set; }

	public Vector3 Position { get; set; }

	public Quaternion Orientation { get; set; }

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
	public virtual bool Equals(LocationPlotContainerDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationPlotContainerDescription(LocationPlotContainerDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int Index, out PlotContainerEntityIds EntityIds, out PlotContainerDescription Description, out PlotContainerContextDescription Context, out CollidersDescription Colliders, out Vector3 InteractPoint, out InteractDescription InteractDescription, out Vector3 Position, out Quaternion Orientation)
	{
		Index = default;
		EntityIds = null;
		Description = null;
		Context = null;
		Colliders = null;
		InteractPoint = default;
		InteractDescription = null;
		Position = default;
		Orientation = default;
	}
}
