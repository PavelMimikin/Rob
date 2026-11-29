using UnityEngine;
using UnityEngine.UI;

namespace UI;

public class BarView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _rect1;

	private Image _image;

	private (float from, float to) _first;

	private (float from, float to) _second;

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

	private void SetValues(RectTransform rect, (float from, float to) pos)
	{
	}
}
