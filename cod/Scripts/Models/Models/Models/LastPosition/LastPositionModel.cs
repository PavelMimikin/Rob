using System.Numerics;

namespace Models.Models.LastPosition
{
	public class LastPositionModel
	{
		public float X { get; set; }

		public float Y { get; set; }

		public float Z { get; set; }

		public Vector3 Value
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}
	}
}
