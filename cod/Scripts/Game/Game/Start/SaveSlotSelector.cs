using System.Threading.Tasks;
using UnityEngine;

namespace Game.Start
{
	public class SaveSlotSelector : MonoBehaviour
	{
		[SerializeField]
		private GameObject _saveButtonTemplate;

		[SerializeField]
		private RectTransform _parent;

		private TaskCompletionSource<AuthorizationSetup> _tcs;

		public Task<AuthorizationSetup> ChooseSave(AuthorizationSetup[] setups)
		{
			return null;
		}
	}
}
