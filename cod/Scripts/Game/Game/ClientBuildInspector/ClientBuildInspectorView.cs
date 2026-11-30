using System;
using UI;
using UnityEngine;

namespace Game.ClientBuildInspector
{
	public class ClientBuildInspectorView : MonoBehaviour
	{
		[SerializeField]
		private ClickButtonView _saveButton;

		private Action _saveAction;

		public bool IsShown
		{
			get
			{
				return false;
			}
		}

		public void Show(Action saveAction)
		{
		}

		public void Hide()
		{
		}

		private void Update()
		{
		}
	}
}
