using Models.Data.Bollard;
using Models.References.Bollard;

namespace Game.Battle.Entities.Player.Bollard
{
	public class BollardActiveModel
	{
		public BollardData BollardData { get; private set; }

		public LocationBollardDescription LocationBollardDescription { get; private set; }

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public bool NeedPlaySound { get; set; }

		public bool IsBollardOnCooldown { get; set; }

		public void SetData(LocationBollardDescription locationBollardDescription, BollardData bollardData)
		{
		}

		public void Clear()
		{
		}
	}
}
