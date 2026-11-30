using System.Collections.Generic;
using Models.Utils.Collections;
using Unity.Mathematics;
using UnityEngine;
using Utils.Builder.Content.Grass.Scripts.Data;

namespace Utils.Grass.Scripts.Editor
{
	[CreateAssetMenu(fileName = "PrototypesSettingsViewDescriptions", menuName = "ScriptableObjects/Prototypes/PrototypesSettingsViewDescriptions")]
	public class PrototypesSettingsViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<PrototypeSettingsViewDescription> _list;

		private readonly Dictionary<PrototypeViewDescription, PrototypeSettingsViewDescription> _dictionary;

		[field: SerializeField]
		public float2 DefaultVisibleDistance { get; private set; }

		[field: SerializeField]
		public float DefaultLodSwitchOffsetDistance { get; private set; }

		[field: SerializeField]
		public Shader DepthPrePassShader { get; set; }

		public ReadOnlyDictionaryNonAlloc<PrototypeViewDescription, PrototypeSettingsViewDescription> Dictionary { get; private set; }

		public PrototypeSettingsViewDescription this[PrototypeViewDescription prototype]
		{
			get
			{
				return null;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
