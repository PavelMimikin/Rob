using UI;
using UnityEngine;

namespace Game.Battle
{
	public class StartGamePersonalInformation : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<string> IntroNumber { get; private set; }

		[field: SerializeField]
		public TextLabel<string> IntroNickname { get; private set; }

		[field: SerializeField]
		public TextLabel<string> IntroDate { get; private set; }

		public void UpdateText(string number, string nickname, string date)
		{
		}

		public void Disable()
		{
		}
	}
}
