using System;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI
{
	[Serializable]
	public class LoadingView : MonoBehaviour
	{
		[SerializeField]
		private StateElementBase _loadingState;

		public void SetLoading(bool loading)
		{
		}
	}
}
