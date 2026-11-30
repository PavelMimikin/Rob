using UnityEngine;
using UnityEngine.UI;

namespace Kefir.LayoutWrap
{
	public class AspectRatioFitterWrap : AspectRatioFitter, IResetWrap
	{
		[SerializeField]
		private bool _useInPlayMode;

		private bool _disableOnNextUpdate;

		protected override void Update()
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
