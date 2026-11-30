using UnityEngine;

namespace Game.Global.Chat
{
	[CreateAssetMenu(fileName = "BadWords", menuName = "ScriptableObjects/BadWords/BadWordsPostprocessor")]
	public class BadWordsPostprocessorViewDescription : ScriptableObject
	{
		[SerializeField]
		private string _replacement;

		[SerializeField]
		private string[] _patterns;

		public string ReplaceBadWords(string message)
		{
			return null;
		}
	}
}
