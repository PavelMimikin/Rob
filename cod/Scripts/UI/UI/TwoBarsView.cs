using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class TwoBarsView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _rect1;

		[SerializeField]
		private RectTransform _rect2;

		[SerializeField]
		private bool _updateEachFrame;

		private Image _imageFirst;

		private Image _imageSecond;

		[TupleElementNames(new string[] { "from", "to" })]
		private ValueTuple<float, float> _first;

		[TupleElementNames(new string[] { "from", "to" })]
		private ValueTuple<float, float> _second;

		private bool _inited;

		public void SetProgress(float from, float to, bool isFirst)
		{
		}

		public void SetColor(Color color, bool isFirst)
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void SetValues(RectTransform rect, [TupleElementNames(new string[] { "from", "to" })] ValueTuple<float, float> pos)
		{
		}
	}
}
