using System;
using System.Collections.Generic;
using Models.References.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Car.Stats
{
	public class CarStatsCurveView : MonoBehaviour
	{
		[SerializeField]
		private Image _image;

		[SerializeField]
		protected Color _backgroundColor;

		private Texture2D _texture;

		private float _width;

		private float _height;

		private float _minX;

		private float _maxX;

		private float _minY;

		private float _maxY;

		private float _zeroValueY;

		private bool _drawVerticalLines;

		private bool _drawZeroValueY;

		private float[] _curvePoints;

		private int _curvePointsLength;

		private readonly List<ValueTuple<float, Color>> _verticalMarks;

		public void Initialize(int width, int height, float minX, float maxX, float minY, float maxY, float zeroValueY, bool drawVerticalLines, bool drawZeroValueY)
		{
		}

		public void SetCurve(Curve curve)
		{
		}

		public void SetCurve(float[] curvePoints, int curvePointsLength)
		{
		}

		public void ClearCurve()
		{
		}

		private void UpdateCapacity(int newCapacity)
		{
		}

		public void AddVerticalMark(float curveValue, Color color)
		{
		}

		public void ClearMarks()
		{
		}

		public void DrawGraph()
		{
		}

		private void DrawLine(Texture2D texture, Vector2 p1, Vector2 p2, Color color)
		{
		}

		private void DestroyTexture()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
