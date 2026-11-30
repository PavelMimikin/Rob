using System.Collections.Generic;
using Common.ReactCore;

namespace UnityEngine.UIElements.DropMenu
{
	public class DropMenuItemsController : IController
	{
		private readonly DropMenuModel _model;

		private readonly VisualElement _container;

		private readonly Dictionary<string, IController> _controllers;

		public DropMenuItemsController(DropMenuModel model, VisualElement container)
		{
		}

		public void Deactivate()
		{
		}

		public void Activate()
		{
		}

		private void OnCleared()
		{
		}

		private void OnAdded(string value)
		{
		}

		private void OnRemoved(string value)
		{
		}
	}
}
