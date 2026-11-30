using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Builder;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.References.PlotContainers
{
	public class LocationPlotContainerDescription : IEquatable<LocationPlotContainerDescription>
	{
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

		public int Index { get; set; }

		public PlotContainerEntityIds EntityIds { get; set; }

		public PlotContainerDescription Description { get; set; }

		public PlotContainerContextDescription Context { get; set; }

		public CollidersDescription Colliders { get; set; }

		public Vector3 InteractPoint { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public Vector3 Position { get; set; }

		public Quaternion Orientation { get; set; }

		public LocationPlotContainerDescription(int Index, PlotContainerEntityIds EntityIds, PlotContainerDescription Description, PlotContainerContextDescription Context, CollidersDescription Colliders, Vector3 InteractPoint, InteractDescription InteractDescription, Vector3 Position, Quaternion Orientation)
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
		public static bool operator !=(LocationPlotContainerDescription left, LocationPlotContainerDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationPlotContainerDescription left, LocationPlotContainerDescription right)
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
		public virtual bool Equals(LocationPlotContainerDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationPlotContainerDescription([System.Runtime.CompilerServices.Nullable(1)] LocationPlotContainerDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int Index, out PlotContainerEntityIds EntityIds, out PlotContainerDescription Description, out PlotContainerContextDescription Context, out CollidersDescription Colliders, out Vector3 InteractPoint, out InteractDescription InteractDescription, out Vector3 Position, out Quaternion Orientation)
		{
			Index = default(int);
			EntityIds = null;
			Description = null;
			Context = null;
			Colliders = null;
			InteractPoint = default(Vector3);
			InteractDescription = null;
			Position = default(Vector3);
			Orientation = default(Quaternion);
		}
	}
}
