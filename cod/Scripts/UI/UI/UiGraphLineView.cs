using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	[RequireComponent(typeof(CanvasRenderer))]
	public class UiGraphLineView : MaskableGraphic, ISerializationCallbackReceiver
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Point : IEquatable<Point>
		{
			[CompilerGenerated]
			private readonly long _003CX_003Ek__BackingField;

			[CompilerGenerated]
			private readonly long _003CY_003Ek__BackingField;

			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long X
			{
				[CompilerGenerated]
				get
				{
					return _003CX_003Ek__BackingField;
				}
			}

			public long Y
			{
				[CompilerGenerated]
				get
				{
					return _003CY_003Ek__BackingField;
				}
			}

			public Point(long X, long Y)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Point left, Point right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Point left, Point right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Point other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Point(Point original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long X, out long Y)
			{
				X = default(long);
				Y = default(long);
			}
		}

		[SerializeField]
		[Min(0f)]
		private float _thickness;

		[SerializeField]
		[Range(0f, 1f)]
		private float _minAlpha;

		[SerializeField]
		[Range(0f, 1f)]
		private float _maxAlpha;

		private readonly List<Point> _points;

		private readonly List<Vector2> _positions;

		[TupleElementNames(new string[] { "Min", "Max" })]
		private ValueTuple<long, long> _rangeX;

		[TupleElementNames(new string[] { "Min", "Max" })]
		private ValueTuple<long, long> _rangeY;

		private long _intervalX;

		private long _intervalY;

		private float _halfThickness;

		public void SetHorizontalAxis(long min, long max, long interval)
		{
		}

		public void SetVerticalAxis(long min, long max, long interval)
		{
		}

		public void SetPoints(List<Point> points)
		{
		}

		public bool TryGetNearestPoint(Vector2 localPosition, out Vector2 pointPosition, out int index)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			pointPosition = default(Vector2);
			index = default(int);
			return false;
		}

		protected override void OnPopulateMesh(VertexHelper vertexHelper)
		{
		}

		private void UpdatePositions()
		{
		}

		private void UpdateGradient(VertexHelper vertexHelper)
		{
		}

		private Color GetGradientColor(float positionY)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		private void UpdateLine(VertexHelper vertexHelper)
		{
		}

		private Vector2 GetOffset(int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static void AddQuads(VertexHelper vertexHelper, int firstVertex, int pointsCount)
		{
		}

		private static Vector2 GetNormal(Vector2 direction)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
