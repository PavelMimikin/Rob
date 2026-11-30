using System;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	public struct EdgePair : IEquatable<EdgePair>
	{
		public int vertexID0;

		public int vertexID1;

		public EdgePair(int vertexID0, int vertexID1)
		{
			this.vertexID0 = 0;
			this.vertexID1 = 0;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		bool IEquatable<EdgePair>.Equals(EdgePair pair)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
