using System.Runtime.CompilerServices;
using Utils.Geometry;

namespace Game.Battle.Entities.Car.Soaking
{
	public class CarSoakingModel
	{
		[CompilerGenerated]
		private readonly OrientedBoundingBoxData _003CViewOBB_003Ek__BackingField;

		public bool Enabled { get; set; }

		public OrientedBoundingBoxData ViewOBB
		{
			[CompilerGenerated]
			get
			{
				return _003CViewOBB_003Ek__BackingField;
			}
		}

		public CarSoakingModel(OrientedBoundingBoxData viewObb)
		{
		}
	}
}
