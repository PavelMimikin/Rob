using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	[Serializable]
	public class ImageView
	{
		[SerializeField]
		private Image _image;

		private bool? _enabled;

		private RectTransform _rectTransform;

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

		public RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}

		public void SetSprite(Sprite sprite)
		{
		}

		public void SetColor(Color color)
		{
		}

		public void SetMaterial(Material material)
		{
		}
	}
}
