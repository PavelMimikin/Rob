using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Map.MapObjectInfoPanelViews
{
	public class MapObjectInfoOwnerView : MonoBehaviour
	{
		public enum HasOwner
		{
			None = 0,
			Player = 1
		}

		[SerializeField]
		private TMP_Text _value;

		[SerializeField]
		private EnumStateElement<HasOwner> _hasOwnerState;

		[SerializeField]
		private Text<string, string> _owner;

		[SerializeField]
		private Text _noOwner;

		[SerializeField]
		private Text _unknownOwner;

		public void SetOwner(string ownerTag, string ownerName)
		{
		}

		public void SetNoOwner()
		{
		}

		public void SetUnknownOwner()
		{
		}
	}
}
