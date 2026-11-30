using UI;
using UnityEngine;

namespace Game.Battle.Prison
{
	public class PrisonImprisonmentView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<int> AddYearsText { get; private set; }

		[field: SerializeField]
		public TextLabel<int> TotalYearsText { get; private set; }
	}
}
