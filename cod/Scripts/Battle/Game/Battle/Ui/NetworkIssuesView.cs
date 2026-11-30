using Game.Battle.UiUpdater;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class NetworkIssuesView : MonoBehaviour
	{
		[field: SerializeField]
		[field: EnumInfo(typeof(NetworkIssuesViewUpdater.NetworkIssueTypes))]
		public EnumStateElement<NetworkIssuesViewUpdater.NetworkIssueTypes> StateElement { get; private set; }
	}
}
