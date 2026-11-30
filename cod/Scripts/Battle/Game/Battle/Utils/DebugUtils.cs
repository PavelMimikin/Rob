using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Framework.Core.Now;
using Models.MathUtils;
using UnityEngine;

namespace Game.Battle.Utils
{
	public static class DebugUtils
	{
		[TupleElementNames(new string[] { "ts", "counter", null })]
		private class DurationComparer : Comparer<ValueTuple<long, long, Action>>
		{
			public override int Compare([TupleElementNames(new string[] { "ts", "counter", null })] ValueTuple<long, long, Action> x, [TupleElementNames(new string[] { "ts", "counter", null })] ValueTuple<long, long, Action> y)
			{
				return 0;
			}
		}

		private const float _height = 0.01f;

		[TupleElementNames(new string[] { "ts", "counter", "action" })]
		private static readonly SortedSet<ValueTuple<long, long, Action>> _gizmos;

		private static INow _now;

		private static long _counter;

		public static void Init(GizmosContainer gizmosContainer, INow now)
		{
		}

		private static void OnDrawGizmos()
		{
		}

		public static void DrawLine(float x1, float y1, float x2, float y2, Color color, float duration)
		{
		}

		public static void DrawLine(float x1, float y1, float z1, float x2, float y2, float z2, Color color, float duration)
		{
		}

		public static void DrawLine(Vector3 from, Vector3 to, Color color, float duration)
		{
		}

		public static void DrawRect(float x, float y, Vector2 rect, Color color, float duration, bool isCenterPoint = true)
		{
		}

		public static void DrawRect(float x1, float y1, float x2, float y2, Color color, float duration)
		{
		}

		public static void DrawRect3D(Vector3 position, Vector3 size, Color color, float duration)
		{
		}

		public static void DrawRect3D(float x1, float y1, float z1, float x2, float y2, float z2, Color color, float duration)
		{
		}

		public static void DrawBox([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, Color color)
		{
		}

		public static void DrawPoint([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Color color, float scale = 1f, float duration = 0f, bool depthTest = true)
		{
		}

		public static void DrawWireSphere([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
		{
		}

		public static void DrawGrid(float length, float step, Color color, float duration)
		{
		}

		public static void DrawCapsule(Vector3 position, float length, float radius, Color color, long duration)
		{
		}

		public static void DrawObbs(IReadOnlyList<OBB> obbs, IRegisterDisposable registerDisposable)
		{
		}

		public static void DrawObb(OBB obb, IRegisterDisposable registerDisposable)
		{
		}

		public static Vector3 ToUnityVector3(Vector3 vector)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
