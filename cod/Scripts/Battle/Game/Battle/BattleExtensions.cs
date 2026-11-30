using System;
using System.Collections.Generic;
using Models.References.Battle;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle
{
	public static class BattleExtensions
	{
		private static readonly Random _random;

		public static T Random<T>(this IReadOnlyList<T> array)
		{
			return default(T);
		}

		public static void Shuffle<T>(this IList<T> array)
		{
		}

		public static Color SetAlpha(this Color color, float alpha)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		public static void SetAlpha(this Graphic image, float alpha)
		{
		}

		public static PlayerRole ToRole(this PlayerRoleDescription role)
		{
			return PlayerRole.Settler;
		}

		public static Vector3 ToPositive(this Vector3 vec)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
