using System;
using TMPro;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateTextMeshProStyleInfo : StateInfo<TMP_Text>
	{
		[SerializeField]
		private TextAlignmentOptions _alignment;

		[SerializeField]
		private FontStyles _fontStyle;

		[SerializeField]
		private float _fontSize;

		public override void Apply(TMP_Text target)
		{
		}

		public override void Take(TMP_Text target)
		{
		}
	}
}
