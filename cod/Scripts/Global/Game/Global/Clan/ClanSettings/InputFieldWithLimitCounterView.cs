using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanSettings
{
	public class InputFieldWithLimitCounterView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _characterCounter;

		private int _characterLimit;

		private int _previousCount;

		[field: SerializeField]
		public InputFieldView InputField { get; private set; }

		private void Update()
		{
		}

		public void SetCharacterLimit(int value)
		{
		}
	}
}
