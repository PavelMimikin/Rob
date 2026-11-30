using TMPro;
using UI;
using UnityEngine;

namespace Game.MainMenu.EditNickname
{
	public class EditNicknameView : MonoBehaviour
	{
		[field: SerializeField]
		public TextMeshProUGUI SelectedNickname { get; private set; }

		[field: SerializeField]
		public CompositeButtonView EditButton { get; private set; }
	}
}
