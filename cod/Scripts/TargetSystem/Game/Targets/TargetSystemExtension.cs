using Framework.Core.Collections;

namespace Game.Targets
{
	public static class TargetSystemExtension
	{
		public static int GetMaxPriority(this ReadOnly.List<ITargetAction> targetActions)
		{
			return 0;
		}
	}
}
