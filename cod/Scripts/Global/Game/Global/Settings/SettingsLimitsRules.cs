using System;
using Game.Common;
using Inputs;
using Models.Models.PrimitiveModel;
using UnityEngine;

namespace Game.Global.Settings
{
	public static class SettingsLimitsRules
	{
		public static void Restrict(SettingsModel settings, SettingsPreset preset, ResolutionViewDescription resolutionViewDescription, DeviceId deviceId)
		{
		}

		private static void ResetHiddenKeyboardMouseBattleAssistance(SettingsModel settings, SettingsPreset preset)
		{
		}

		private static bool IsPresetStreamingMipmapsMemoryBudget(int budget, SettingsPreset preset)
		{
			return false;
		}

		private static void Clamp(IPrimitiveModel<float> setting, Vector2 range, float defaultValue)
		{
		}

		private static void ResetUndefined<TEnum>(IPrimitiveModel<int> setting, TEnum defaultValue) where TEnum : Enum
		{
		}
	}
}
