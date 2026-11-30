using System.Numerics;

namespace Models.Models.LastOrientation
{
	public class LastOrientationModel
	{
		public float X { get; set; }

		public float Y { get; set; }

		public float Z { get; set; }

		public float W { get; set; }

		public Quaternion Value
		{
			get
			{
				return default(Quaternion);
			}
			set
			{
			}
		}
	}
}
