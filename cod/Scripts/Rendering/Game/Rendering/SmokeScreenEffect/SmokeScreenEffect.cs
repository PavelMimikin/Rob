using System.Collections.Generic;
using UnityEngine;

namespace Game.Rendering.SmokeScreenEffect
{
	public static class SmokeScreenEffect
	{
		private static readonly Dictionary<Camera, SmokeScreenPropertiesRuntime> _properties;

		public static void Set(Camera camera, SmokeScreenPropertiesRuntime properties)
		{
		}

		public static bool TryGetPropertiesForCamera(Camera camera, out SmokeScreenPropertiesRuntime properties)
		{
			properties = default(SmokeScreenPropertiesRuntime);
			return false;
		}

		public static void Remove(Camera camera)
		{
		}

		internal static SmokeScreenPropertiesRuntime GetProperties(Camera camera, SmokeScreenSettings settings)
		{
			return default(SmokeScreenPropertiesRuntime);
		}
	}
}
