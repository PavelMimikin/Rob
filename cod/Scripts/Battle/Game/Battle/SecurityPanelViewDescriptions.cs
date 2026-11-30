using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Models.References.SecurityPanel;
using UnityEngine;

namespace Game.Battle
{
	[CreateAssetMenu(fileName = "SecurityPanelViewDescriptions", menuName = "ScriptableObjects/ViewDescription/SecurityPanelViewDescriptions")]
	public class SecurityPanelViewDescriptions : ScriptableObject, ISerializationCallbackReceiver, IEnumerable<SecurityPanelViewDescription>, IEnumerable
	{
		[SerializeField]
		private List<SecurityPanelViewDescription> _list;

		private readonly Dictionary<string, SecurityPanelViewDescription> _dictionary;

		[field: SerializeField]
		public Event Haked { get; private set; }

		public SecurityPanelViewDescription this[SecurityPanelDescription description]
		{
			get
			{
				return null;
			}
		}

		public SecurityPanelViewDescription this[string id]
		{
			get
			{
				return null;
			}
		}

		public string[] AlarmsPanels { get; private set; }

		public string[] CamerasPanels { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public IEnumerator<SecurityPanelViewDescription> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
