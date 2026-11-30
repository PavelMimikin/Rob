using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class BarView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _rect1;

		private Image _image;

		[TupleElementNames(new string[] { "from", "to" })]
		private ValueTuple<float, float> _first;

		[TupleElementNames(new string[] { "from", "to" })]
		private ValueTuple<float, float> _second;

		private bool _inited;

		public void Set(float from, float to)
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
