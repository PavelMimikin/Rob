using System;
using UnityEngine;
using UnityEngine.UI;

namespace Utils.UiState
{
	[Serializable]
	public class StateTypedImageInfo : StateImageInfo
	{
		[SerializeField]
		private Image.Type _type;

		public Image.Type Type
		{
			get
			{
				return Image.Type.Simple;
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
