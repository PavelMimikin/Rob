using System.Collections.Generic;
using LODGroupQuality;
using UnityEngine;

namespace Game.Rendering.OutZones
{
	[RequireComponent(typeof(MaterialInstanceProvider))]
	public class OutZonesStencilView : MonoBehaviour
	{
		private static readonly int _stencilEnableID;

		private static readonly List<Material> _materialInstances;

		[SerializeField]
		private MaterialInstanceProvider _materialInstanceProvider;

		private void Reset()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void UpdateStencil(bool isEnable)
		{
		}
	}
}
