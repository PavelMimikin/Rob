using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Cinemachine.Utility
{
	public class CinemachineDebug
	{
		public delegate void OnGUIDelegate();

		private static HashSet<Object> mClients;

		public static OnGUIDelegate OnGUIHandlers;

		private static List<StringBuilder> mAvailableStringBuilders;

		public static void ReleaseScreenPos(Object client)
		{
		}

		public static Rect GetScreenPos(Object client, string text, GUIStyle style)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Rect);
		}

		public static StringBuilder SBFromPool()
		{
			return null;
		}

		public static void ReturnToPool(StringBuilder sb)
		{
		}
	}
}
