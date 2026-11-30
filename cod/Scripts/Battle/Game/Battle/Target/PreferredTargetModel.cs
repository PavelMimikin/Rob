using Game.Targets;

namespace Game.Battle.Target
{
	public class PreferredTargetModel
	{
		private readonly TargetModel _target;

		private readonly TargetModel _inVehicleTarget;

		public TargetModel PreferredTarget
		{
			get
			{
				return null;
			}
		}

		public PreferredTargetModel(TargetModel target, TargetModel inVehicleTarget)
		{
		}
	}
}
