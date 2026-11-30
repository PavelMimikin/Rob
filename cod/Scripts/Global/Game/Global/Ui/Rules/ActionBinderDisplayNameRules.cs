using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace Game.Global.UI.Rules
{
	public static class ActionBinderDisplayNameRules
	{
		private const string _virtualActions = "<VirtualActions>";

		public const string EmptyBind = "<VirtualActions>/Empty";

		private const InputControlPath.HumanReadableStringOptions _humanReadableOptions = InputControlPath.HumanReadableStringOptions.OmitDevice | InputControlPath.HumanReadableStringOptions.UseShortNames;

		public static readonly HashSet<InputAction> IsHoldActions;

		private static readonly Dictionary<string, string> _displayNameCache;

		private static readonly Dictionary<string, string> _nameMapper;

		public static bool ContainsVirtualActions(string bindingName)
		{
			return false;
		}

		public static void InitHoldMap(InputActions inputActions)
		{
		}

		public static void WarmUpDisplayNames(InputActionAsset actionAsset)
		{
		}

		public static string GetHumanReadableBindingName(InputBinding binding)
		{
			return null;
		}
	}
}
