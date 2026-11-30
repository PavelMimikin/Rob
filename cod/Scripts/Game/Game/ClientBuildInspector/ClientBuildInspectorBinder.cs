using System.Collections.Generic;
using Core;
using Game.Start;
using UnityEngine.InputSystem;

namespace Game.ClientBuildInspector
{
	public class ClientBuildInspectorBinder
	{
		private readonly List<IClientBuildInspectorReporter> _reporters;

		private readonly ClientBuildInspectorView _view;

		private readonly CursorLockModel _cursorLockModel;

		private readonly InputAction _inspectorAction;

		private readonly string _publicKeyXml;

		public static void Bind(Game game, ClientBuildInspectorView view, Options options)
		{
		}

		private ClientBuildInspectorBinder(Game game, ClientBuildInspectorView view, Options options)
		{
		}

		private void OnInspectorPerformed(InputAction.CallbackContext context)
		{
		}

		private void HideInspector()
		{
		}

		private void SaveReport()
		{
		}

		private string BuildReport()
		{
			return null;
		}
	}
}
