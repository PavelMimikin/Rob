using System.Numerics;
using Models.Models.PositionModel;

namespace Models.Models.InteractPosition
{
	public class InteractPositionModel : IPositionModel
	{
		public float X { get; private set; }

		public float Y { get; private set; }

		public float Z { get; private set; }

		public void Set(Vector3 position)
		{
		}
	}
}
