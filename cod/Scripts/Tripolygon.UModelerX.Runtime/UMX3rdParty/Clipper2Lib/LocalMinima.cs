using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct LocalMinima
	{
		public readonly Vertex vertex;

		public readonly PathType polytype;

		public readonly bool isOpen;

		public LocalMinima(Vertex vertex, PathType polytype, bool isOpen = false)
		{
			this.vertex = null;
			this.polytype = PathType.Subject;
			this.isOpen = false;
		}

		public static bool operator ==(LocalMinima lm1, LocalMinima lm2)
		{
			return false;
		}

		public static bool operator !=(LocalMinima lm1, LocalMinima lm2)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
