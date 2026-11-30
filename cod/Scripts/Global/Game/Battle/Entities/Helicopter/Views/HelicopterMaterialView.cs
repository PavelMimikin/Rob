using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Battle.Entities.Helicopter.Views
{
	public class HelicopterMaterialView : MonoBehaviour
	{
		[field: SerializeField]
		public List<Renderer> Renderers { get; private set; }

		public void ChangeLightProbesMode(LightProbeUsage lightProbeUsage)
		{
		}
	}
}
