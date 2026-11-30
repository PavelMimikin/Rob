using TMPro;
using UnityEngine;

namespace Utils.TweenAnimation
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public abstract class TextTweenAnimation : FloatTweenAnimation
	{
		private TextMeshProUGUI _text;

		protected TextMeshProUGUI Text
		{
			get
			{
				return null;
			}
		}
	}
}
