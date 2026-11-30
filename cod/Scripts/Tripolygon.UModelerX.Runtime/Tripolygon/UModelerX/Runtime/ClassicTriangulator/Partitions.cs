using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator
{
	public class Partitions
	{
		public List<Edge> positives;

		public List<Edge> negatives;

		public List<Edge> coPositive;

		public List<Edge> coNegative;

		public void Join(Partitions partitions)
		{
		}
	}
}
