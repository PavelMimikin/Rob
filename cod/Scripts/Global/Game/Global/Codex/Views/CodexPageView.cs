using System;
using Game.Global.UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.Codex.Views
{
	public class CodexPageView : MonoBehaviour
	{
		[Serializable]
		public struct Tip
		{
			public GameObject Root;

			public Image Image;

			public LocalizeStringEvent Title;

			public LocalizeStringEvent Description;

			public LoadingView LoadingView;
		}

		public enum CodexMode
		{
			OnlyImage = 0,
			ImageDescription = 1,
			ImageTitleDescription = 2
		}

		[SerializeField]
		private EnumStateElement<CodexMode> _mode;

		[field: SerializeField]
		public Tip[] Tips { get; private set; }

		public void SetMode(CodexMode mode)
		{
		}
	}
}
