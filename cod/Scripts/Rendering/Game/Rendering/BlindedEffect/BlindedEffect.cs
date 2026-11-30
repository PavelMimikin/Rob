using System.Collections.Generic;
using UnityEngine;

namespace Game.Rendering.BlindedEffect
{
	public static class BlindedEffect
	{
		private static readonly Dictionary<Camera, BlindingPropertiesRuntime> _properties;

		public static void Set(Camera camera, BlindingPropertiesRuntime properties)
		{
		}

		public static bool TryGetPropertiesForCamera(Camera camera, out BlindingPropertiesRuntime properties)
		{
			properties = default(BlindingPropertiesRuntime);
			return false;
		}

		public static void Remove(Camera camera)
		{
		}

		internal static BlindingPropertiesRuntime GetProperties(Camera camera)
		{
			return default(BlindingPropertiesRuntime);
		}
	}
}
