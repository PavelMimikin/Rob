using UnityEngine;
using UnityEngine.UI;

namespace Game
{
	[RequireComponent(typeof(CanvasScaler))]
	[ExecuteAlways]
	public class CanvasScalerView : MonoBehaviour
	{
		private CanvasScaler _canvasScaler;

		[SerializeField]
		private CanvasScalerViewDescription _scalerDescription;

		private int _width;

		private int _height;

		private float _match;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void UpdateMatch()
		{
		}

		private bool IsLongScreen()
		{
			return false;
		}

		private bool IsIpadScreen()
		{
			return false;
		}
	}
}
