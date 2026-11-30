using System.Collections.Generic;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Global.UI.Tooltip
{
	public class DamageDistanceGraphView : MonoBehaviour
	{
		[Header("Шаг между сепараторами")]
		[SerializeField]
		private int _separatorStep;

		[TooltipIcon("Масштабирует процентно сверху и справа от границ", "https://confluence.i.kefir.games/display/TPSO/Damage+Distance+Graph")]
		[Header("Скалирование графика относительно его бекграунда")]
		[SerializeField]
		private Vector2 _indentGraphPercent;

		[SerializeField]
		private RectTransform _container;

		[SerializeField]
		private RectTransform[] _separators;

		[SerializeField]
		private RectTransform[] _lines;

		[SerializeField]
		private RectTransform[] _dots;

		[SerializeField]
		private RectTransform[] _xValues;

		[SerializeField]
		private RectTransform[] _yValues;

		private Vector2 _limit;

		private Vector2 GetPoint(float x, float y)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public void DrawLines(IReadOnlyList<Vector2> points, float xMax)
		{
		}

		private void DrawSeparators()
		{
		}

		private void DrawGraph(IReadOnlyList<Vector2> points)
		{
		}

		private void UpdateVisibility(int count)
		{
		}

		private void DrawLine(Vector2 start, Vector2 end, int index)
		{
		}

		private void DrawDot(Vector2 point, int index, bool addText, float yValue = 0f, float xValue = 0f)
		{
		}
	}
}
