using UnityEngine;

namespace Utils.SymbolicLinks
{
	public class SymbolicLinkFolders : ScriptableObject
	{
		[field: SerializeField]
		public string[] Folders { get; private set; }
	}
}
