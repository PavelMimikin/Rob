using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public interface IEditorObject
	{
		string CurrentEditor { get; set; }

		bool IsEnabled { get; }

		string GUID { get; }

		bool IsCheckActivate();

		int GetInstanceID();

		Transform GetTransform();

		GameObject GetGameObject();

		void OnInitialize();

		void OnEnterEditor();

		void OnExitEditor();
	}
}
