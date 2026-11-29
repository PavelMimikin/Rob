using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Tripolygon.UModelerX.Runtime;

public abstract class IHandles
{
	public abstract Color HandleColor { get; set; }

	public abstract Color XAxisColor { get; }

	public abstract Color YAxisColor { get; }

	public abstract Color ZAxisColor { get; }

	public abstract Color SelectedColor { get; }

	public static Vector2 ScreenScaledFactor
	{
		[CompilerGenerated]
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public abstract void SetZTest(CompareFunction compareFun);

	public abstract void SetColor(Color color);

	public abstract Color GetColor();

	public abstract Color GetSelectedColor();

	public abstract void SetMatrix(Matrix4x4 matrix);

	public abstract Matrix4x4 GetMatrix();

	public abstract void BeginGUI();

	public abstract void EndGUI();

	public abstract void Label(Vector3 position, string text, GUIStyle style = null);

	public abstract void DrawLine(Vector3 p0, Vector3 p1, float thickness = 0f);

	public abstract void DrawLines(Vector3[] lineSegments, float thickness = 0f);

	public abstract void DrawLines(Vector3[] points, int[] segmentIndices, float thickness = 0f);

	public abstract void DrawAALine(Vector3 p0, Vector3 p1, float thickness);

	public abstract void DrawCube(Vector3 pos, float size);

	public abstract void DrawCylinder(Vector3 pos, Quaternion rot, float size);

	public abstract void DrawDotCap(Vector3 pos, Quaternion rot, float size);

	public abstract void DrawCircleCap(Vector3 pos, Quaternion rot, float size);

	public abstract void DrawSphere(Vector3 pos, float radius);

	public abstract void DrawArrowCap(int controlID, Vector3 pos, Quaternion rot, float size);

	public abstract void DrawArrow(Vector3 p0, Vector3 p1, float capSizeMin = 0.2f, float capSizeMax = 1f);

	public abstract bool PositionHandle(Vector3 pos, Quaternion rot, out Vector3 newPos);

	public abstract bool RotationHandle(Quaternion rot, Vector3 pos, out Quaternion newRot);

	public abstract bool ScaleHandle(Vector3 scale, Vector3 pos, Quaternion rot, float size, out Vector3 newScale);

	public abstract void CubeHandleCap(Vector3 position, Quaternion rotation, float size, EventType eventType);

	public abstract void DrawSolidRectangleWithOutline(Rect rect, Color faceColor, Color outlineColor);

	public abstract void DrawSolidRectangleWithOutline(Vector3[] verts, Color faceColor, Color outlineColor);

	public abstract void DrawWireDisc(Vector3 center, Vector3 normal, float radius);

	public abstract void DrawSolidDisc(Vector3 center, Vector3 normal, float radius);

	public abstract void DrawText(Vector3 pos, string text, Color color, int fontSize, TextAnchor alignment = (TextAnchor)0);

	public abstract void ConeHandleCap(Vector3 position, Quaternion rotation, float size, EventType eventType);

	public abstract void DrawSolidArc(Vector3 center, Vector3 normal, Vector3 from, float angle, float radius);

	public abstract float GetHandleSize(Vector3 position);

	public void DrawBothArrows(Camera camera, Vector3 v0, Vector3 v1)
	{
	}

	public void DrawTextWithBackRect(Camera camera, Vector3 pos, string text, Color backColor, int fontSize)
	{
	}

	public void DrawRect2D(Camera camera, Vector2 p0, Vector2 p1, Color faceColor, Color outlineColor)
	{
	}

	public static float GetHandleSize(Matrix4x4 matrix, Vector3 position, float pixelSize)
	{
		return 0f;
	}
}
