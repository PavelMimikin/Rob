using UnityEngine;
using UnityEngine.Rendering;
using Utils.LensFlareCullingSystem;

namespace Utils.TweenAnimation
{
	public class LensFlareIntensityTweenAnimation : FloatTweenAnimation
	{
		[SerializeField]
		private LensFlareCullingView lensFlareCullingView;

		[SerializeField]
		private LensFlareComponentSRP _lensFlareComponent;

		protected override void SetValue(float value)
		{
		}
	}
}
