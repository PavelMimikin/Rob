using UnityEngine;
using UnityEngine.UI;

namespace Kefir.LayoutWrap
{
	public class HorizontalLayoutGroupWrap : HorizontalLayoutGroup, IResetWrap
	{
		[SerializeField]
		private bool _useInPlayMode;

		private bool _disableOnNextUpdate;

		private void Update()
		{
		}

		protected void LateUpdate()
		{
		}

		public void Reset()
		{
		}
	}
}
