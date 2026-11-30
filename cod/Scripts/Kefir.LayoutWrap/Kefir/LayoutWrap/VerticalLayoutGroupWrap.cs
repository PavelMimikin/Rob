using UnityEngine;
using UnityEngine.UI;

namespace Kefir.LayoutWrap
{
	public class VerticalLayoutGroupWrap : VerticalLayoutGroup, IResetWrap
	{
		[SerializeField]
		private bool _useInPlayMode;

		private bool _disableOnNextUpdate;

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		public void Reset()
		{
		}
	}
}
