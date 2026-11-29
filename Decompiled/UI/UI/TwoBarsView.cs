using UnityEngine;
using UnityEngine.UI;

namespace UI;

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

	private (float from, float to) _first;

	private (float from, float to) _second;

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

	private void SetValues(RectTransform rect, (float from, float to) pos)
	{
	}
}
