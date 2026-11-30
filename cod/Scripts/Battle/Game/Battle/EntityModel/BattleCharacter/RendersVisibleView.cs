using System.Collections.Generic;
using Kefir.InspectorAttributes;
using UnityEngine;
using Utils.LightProbesManager;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class RendersVisibleView : MonoBehaviour, ISharedRendererProvider
	{
		public enum Mode
		{
			Visible = 0,
			ShadowsOnly = 1,
			NoShadows = 2,
			Invisible = 3
		}

		[SerializeField]
		private Renderer[] _renderers;

		[SerializeField]
		[TooltipIcon("Список исключений изменений shadowCastingMode", null)]
		private Renderer[] _excludeChangeShadowCastingRenderers;

		private static readonly Dictionary<Material, Material> _dictionary;

		private static readonly List<Material> _sharedMaterialsBuffer;

		public List<Renderer> GetRenderers()
		{
			return null;
		}

		public List<Material> GroupRenderersByMaterials()
		{
			return null;
		}

		public void SetVisible(Mode mode)
		{
		}

		private bool IsAvaiableChangeShadowCasting(Renderer renderer)
		{
			return false;
		}
	}
}
