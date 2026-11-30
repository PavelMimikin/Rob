using System.Collections.Generic;
using System.Diagnostics;
using Game.Targets;

namespace Game.Battle.BattleDebug
{
	public static class BattleDebugUtils
	{
		private static readonly Dictionary<ITargetProvider, string> _targets;

		[Conditional("UNITY_EDITOR")]
		public static void AddTargetAction(ITargetProvider targetProvider, string id)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void RemoveTargetAction(ITargetProvider targetProvider)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void ClearTargetActions()
		{
		}
	}
}
