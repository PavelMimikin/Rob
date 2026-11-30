using System;
using UnityEngine;
using UnityEngine.UI;

namespace Utils.UiState
{
	[Serializable]
	public class StateImageInfo : StateGraphicInfoBase<Image>
	{
		[SerializeField]
		private Sprite _sprite;

		[SerializeField]
		private bool _preserveAspect;

		[SerializeField]
		private bool _fillCenter;

		[SerializeField]
		private bool _fillClockwise;

		public Sprite Sprite
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool PreserveAspect
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool FillCenter
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override void Apply(Image target)
		{
		}

		public override void Take(Image target)
		{
		}
	}
}
