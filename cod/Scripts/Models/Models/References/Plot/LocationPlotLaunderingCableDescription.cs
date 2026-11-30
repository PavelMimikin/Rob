using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Interact;

namespace Models.References.Plot
{
	public class LocationPlotLaunderingCableDescription : IEquatable<LocationPlotLaunderingCableDescription>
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

		public int EntityId { get; set; }

		public Vector3 InteractPoint { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public LocationPlotLaunderingCableDescription(int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription)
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
		public static bool operator !=(LocationPlotLaunderingCableDescription left, LocationPlotLaunderingCableDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationPlotLaunderingCableDescription left, LocationPlotLaunderingCableDescription right)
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
		public virtual bool Equals(LocationPlotLaunderingCableDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationPlotLaunderingCableDescription([System.Runtime.CompilerServices.Nullable(1)] LocationPlotLaunderingCableDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription)
		{
			EntityId = default(int);
			InteractPoint = default(Vector3);
			InteractDescription = null;
		}
	}
}
