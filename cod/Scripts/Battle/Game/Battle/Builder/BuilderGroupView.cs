using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Battle.Builder
{
	public class BuilderGroupView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _title;

		[field: SerializeField]
		public BuilderSlotView[] Items { get; private set; }

		public void SetTitle(LocalizedString text)
		{
		}
	}
}
