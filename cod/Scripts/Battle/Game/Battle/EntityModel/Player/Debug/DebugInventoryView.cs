using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugInventoryView : MonoBehaviour
	{
		private const int _limit = 200;

		private static Queue<ValueTuple<Vector3, string>> _queue;

		public static void DrawText(Vector3 position, string text)
		{
		}
	}
}
