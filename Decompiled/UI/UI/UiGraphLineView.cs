using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace UI;

[RequireComponent(typeof(CanvasRenderer))]
public class UiGraphLineView : MaskableGraphic, ISerializationCallbackReceiver
{
	public record Point(long X, long Y)
	{
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public long X { get; }

		public long Y { get; }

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

		[CompilerGenerated]
		public virtual bool Equals(Point? other)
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
			X = default;
			Y = default;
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

	private (long Min, long Max) _rangeX;

	private (long Min, long Max) _rangeY;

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
		pointPosition = default;
		index = default;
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
		return default;
	}

	private void UpdateLine(VertexHelper vertexHelper)
	{
	}

	private Vector2 GetOffset(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static void AddQuads(VertexHelper vertexHelper, int firstVertex, int pointsCount)
	{
	}

	private static Vector2 GetNormal(Vector2 direction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
