using System;
using ColorTheme;
using TMPro;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateTextMeshProColorInfo : StateInfo<TMP_Text>
	{
		[SerializeField]
		private PaletteColor _paletteColor;

		public override void Apply(TMP_Text target)
		{
		}

		public override void Take(TMP_Text target)
		{
		}
	}
}
