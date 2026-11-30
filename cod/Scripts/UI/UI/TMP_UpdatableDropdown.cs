using TMPro;
using UnityEngine;

namespace UI
{
	public class TMP_UpdatableDropdown : TMP_Dropdown
	{
		private GameObject _recentlyCreatedDropdown;

		public void UpdateText()
		{
		}

		protected override GameObject CreateDropdownList(GameObject template)
		{
			return null;
		}
	}
}
