using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.EntityModel.CollectionTable
{
	public class CollectionTableTargetProvider : TargetProvider
	{
		private readonly CollectionTableTargetActions _targetActions;

		public CollectionTableTargetProvider(CollectionTableTargetActions targetActions)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
