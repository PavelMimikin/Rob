using System.Collections.Generic;
using UnityEngine;

namespace Utils.ShadowsCullingSystem
{
	public class ShadowsCullingDataView : MonoBehaviour
	{
		[field: SerializeField]
		public List<MeshRenderer> MeshRenderers { get; private set; }
	}
}
