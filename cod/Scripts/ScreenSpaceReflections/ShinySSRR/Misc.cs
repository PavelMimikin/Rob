using System;
using UnityEngine;

namespace ShinySSRR
{
	public class Misc
	{
		public static T FindObjectOfType<T>(bool includeInactive = false) where T : Object
		{
			return default(T);
		}

		public static Object[] FindObjectsOfType(Type type, bool includeInactive = false)
		{
			return null;
		}

		public static T[] FindObjectsOfType<T>(bool includeInactive = false) where T : Object
		{
			return null;
		}
	}
}
