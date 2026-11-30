using System;
using System.Collections.Generic;
using Framework.Core.Now;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using JetBrains.Annotations;
using UnityEngine;

namespace Core
{
	public static class Extensions
	{
		private class RollbackLayerAssignment : IDisposable
		{
			private readonly List<GameObject> _gameObjects;

			private readonly int _layer;

			private bool _isDisposed;

			public RollbackLayerAssignment(List<GameObject> gameObjects, int layer)
			{
			}

			public void Dispose()
			{
			}
		}

		private static Vector3[] _corners;

		public static Vector3 Vector3(this Vector2 vector2)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector2 Vector2(this Vector3 vector3)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static long Get(this INow now)
		{
			return 0L;
		}

		public static T Random<T>(this ReadOnlyEnum<T> @enum) where T : class, IEnumItem
		{
			return null;
		}

		public static void SetActive(this Component monoBehaviour, bool isActive)
		{
		}

		public static void SetActive(this Component[] components, bool isActive)
		{
		}

		public static void SetActive(this GameObject go, bool isActive)
		{
		}

		public static void SetActive(this GameObject[] objects, bool isActive)
		{
		}

		public static void SetEnabled(this Behaviour behaviour, bool isEnabled)
		{
		}

		public static void SetLayerRecursively(this GameObject go, int layer, string tag = null, int excludingLayer = -1)
		{
		}

		public static IDisposable SwitchLayerToLayerRecursively(this GameObject go, int layerFrom, int layerTo)
		{
			return null;
		}

		private static void GatherTransformsWithLayer(List<GameObject> gameObjects, GameObject root, int layer)
		{
		}

		public static long Clamp(long value, long min, long max)
		{
			return 0L;
		}

		public static Vector2 GetWorldPosition(this RectTransform transform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2 GetWorldPositionYInverse(this RectTransform transform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2 GetWorldSize(this RectTransform transform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Rect GetWorldRect(this RectTransform transform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Rect);
		}

		public static Vector2 WorldToNormalizedUnclamped(this RectTransform transform, Vector2 worldPos)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static void SetPivotWithWorldPositionStays(this RectTransform transform, Vector2 pivot)
		{
		}

		public static Vector2 GetWorldPositionIgnorePivot(this RectTransform transform, Vector2 position)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static void SetWorldPositionIgnorePivot(this RectTransform transform, Vector2 position)
		{
		}

		public static Bounds GetWorldBounds(this Bounds localBounds, Transform transform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		[CanBeNull]
		public static TSource FirstOrDefault<TSource>(this TSource[] source, Func<TSource, bool> predicate)
		{
			return default(TSource);
		}

		public static TSource First<TSource>(this TSource[] source, Func<TSource, bool> predicate)
		{
			return default(TSource);
		}

		[CanBeNull]
		public static TSource FirstOrDefault<TSource>(this List<TSource> source, Func<TSource, bool> predicate)
		{
			return default(TSource);
		}

		public static TSource First<TSource>(this List<TSource> source, Func<TSource, bool> predicate)
		{
			return default(TSource);
		}

		public static string GetFullName(this GameObject gameObject)
		{
			return null;
		}
	}
}
