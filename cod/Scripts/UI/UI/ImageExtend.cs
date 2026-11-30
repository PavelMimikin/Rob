using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	[ExecuteAlways]
	public class ImageExtend : Image
	{
		public enum Options
		{
			None = 0,
			NativeSize = 1,
			NativeSizeShrinkToParent = 2
		}

		public Options SizeOptions;

		private bool? _enabled;

		public bool Enabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected override void OnEnable()
		{
		}

		private void ResolveSize()
		{
		}

		private void SetNativeSizeShrinkToParent()
		{
		}

		public void SetSprite(Sprite value)
		{
		}
	}
}
