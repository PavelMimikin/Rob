using TMPro;
using UnityEngine;

namespace Game.Battle.NetStats
{
	public class NetStatsView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _gameObject;

		[SerializeField]
		public TextMeshProUGUI Titles;

		[SerializeField]
		public TextMeshProUGUI Values;

		private bool? _isEnabled;

		private void Start()
		{
		}

		public void SetEnabled(bool value)
		{
		}
	}
}
