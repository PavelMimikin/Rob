using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Chat.BlackList
{
	public class BlackListItemView : MonoBehaviour
	{
		[field: SerializeField]
		public TMP_Text NicknameLabel { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }
	}
}
