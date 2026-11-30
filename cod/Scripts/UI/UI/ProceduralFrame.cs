using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	[RequireComponent(typeof(CanvasRenderer))]
	[AddComponentMenu("UI/Procedural Frame", 12)]
	public class ProceduralFrame : MaskableGraphic
	{
		public enum StartCorner
		{
			TopLeft = 0,
			TopRight = 1,
			BottomRight = 2,
			BottomLeft = 3
		}

		public enum ProgressMode
		{
			Fill = 0,
			Trail = 1
		}

		[IsReadOnly]
		private struct GradientPoint
		{
			public readonly Vector2 Position;

			public readonly float Distance;

			public readonly Color Color;

			public GradientPoint(Vector2 position, float distance, Color color)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				Position = default(Vector2);
				Distance = 0f;
				Color = default(Color);
			}
		}

		private const float MinSegmentLength = 0.001f;

		private const float MinMiterDenominator = 0.2f;

		private const float MaxMiterScale = 4f;

		private readonly List<Vector2> _points;

		private readonly List<Vector2> _rangePoints;

		private readonly List<GradientPoint> _gradientRangePoints;

		[SerializeField]
		[Range(0f, 1f)]
		private float _progress;

		[SerializeField]
		private ProgressMode _progressMode;

		[SerializeField]
		private StartCorner _startCorner;

		[SerializeField]
		private bool _clockwise;

		[SerializeField]
		private bool _showTrack;

		[SerializeField]
		private bool _showTrackWhenEmpty;

		[SerializeField]
		[Min(0f)]
		private float _thickness;

		[SerializeField]
		[Min(0f)]
		private float _inset;

		[SerializeField]
		[Min(0f)]
		private float _cornerRadius;

		[SerializeField]
		[Range(1f, 12f)]
		private int _cornerSegments;

		[SerializeField]
		[Range(0f, 1f)]
		private float _trailLength;

		[SerializeField]
		[Range(0f, 1f)]
		private float _headLength;

		[SerializeField]
		[Range(0f, 1f)]
		private float _headGradientStart;

		[SerializeField]
		[Range(0f, 1f)]
		private float _headGradientLength;

		[SerializeField]
		private Color _trackColor;

		[SerializeField]
		private Color _scanColor;

		[SerializeField]
		private Color _headColor;

		public float Progress
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void SetProgress(float progress)
		{
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
		}

		private List<Vector2> GetPoints(float left, float right, float bottom, float top)
		{
			return null;
		}

		private void AddSharpPoints(List<Vector2> points, float left, float right, float bottom, float top)
		{
		}

		private static Vector2 GetSharpPoint(int corner, float left, float right, float bottom, float top)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private void AddRoundedPoints(List<Vector2> points, float left, float right, float bottom, float top, float radius)
		{
		}

		private static float GetTotalLength(List<Vector2> points)
		{
			return 0f;
		}

		private void AddRange(VertexHelper vh, List<Vector2> points, float fromDistance, float toDistance, float totalLength, Color colorValue)
		{
		}

		private void AddGradientRange(VertexHelper vh, List<Vector2> points, float fromDistance, float toDistance, float gradientStartDistance, float gradientEndDistance)
		{
		}

		private void AddRangePoints(List<Vector2> points, float fromDistance, float toDistance, List<Vector2> rangePoints)
		{
		}

		private void AddGradientRangePoints(List<Vector2> points, float fromDistance, float toDistance, List<GradientPoint> rangePoints, float gradientStartDistance, float gradientEndDistance, Color scanColor, Color headColor)
		{
		}

		private static void AddGradientSplitPoint(List<GradientPoint> points, Vector2 segmentFrom, Vector2 segmentTo, float segmentStart, float segmentLength, float rangeStart, float rangeEnd, float splitDistance, float gradientStartDistance, float gradientEndDistance, Color scanColor, Color headColor)
		{
		}

		private static void AddGradientPoint(List<GradientPoint> points, Vector2 segmentFrom, Vector2 segmentTo, float segmentStart, float segmentLength, float distance, float gradientStartDistance, float gradientEndDistance, Color scanColor, Color headColor)
		{
		}

		private static void AddGradientPoint(List<GradientPoint> points, Vector2 position, float distance, Color colorValue)
		{
		}

		private static Color EvaluateGradientColor(float distance, float gradientStartDistance, float gradientEndDistance, Color scanColor, Color headColor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		private void AddStroke(VertexHelper vh, List<Vector2> points, Color colorValue, bool closed)
		{
		}

		private void AddGradientStroke(VertexHelper vh, List<GradientPoint> points)
		{
		}

		private static Vector2 GetStrokeOffset(List<Vector2> points, int index, bool closed)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static Vector2 GetGradientStrokeOffset(List<GradientPoint> points, int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static Vector2 GetNormal(Vector2 direction)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private void AddCornerArc(List<Vector2> points, int corner, float left, float right, float bottom, float top, float radius, int cornerSegments)
		{
		}

		private Vector2 GetCornerEntry(int corner, float left, float right, float bottom, float top, float radius)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private Vector2 GetCornerExit(int corner, float left, float right, float bottom, float top, float radius)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static Vector2 GetClockwiseCornerEntry(int corner, float left, float right, float bottom, float top, float radius)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static Vector2 GetClockwiseCornerExit(int corner, float left, float right, float bottom, float top, float radius)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static Vector2 GetCornerCenter(int corner, float left, float right, float bottom, float top, float radius)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static void GetClockwiseCornerAngles(int corner, out float startAngle, out float endAngle)
		{
			startAngle = default(float);
			endAngle = default(float);
		}

		private static int WrapCorner(int corner)
		{
			return 0;
		}

		private static void AddPoint(List<Vector2> points, Vector2 point)
		{
		}

		private static bool IsClosedPath(List<Vector2> points)
		{
			return false;
		}

		private static void AddVertex(VertexHelper vh, Vector2 position, Color colorValue)
		{
		}
	}
}
