using System;
using TMPro;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateTextMeshProInfo : StateInfo<TMP_Text>
	{
		[SerializeField]
		private TextAlignmentOptions _alignment;

		[SerializeField]
		private FontStyles _fontStyle;

		[SerializeField]
		private float _fontSize;

		[SerializeField]
		private Material _fontMaterial;

		public override void Apply(TMP_Text target)
		{
		}

		public override void Take(TMP_Text target)
		{
		}
	}
}
