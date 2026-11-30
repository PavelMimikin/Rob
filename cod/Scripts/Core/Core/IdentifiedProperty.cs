using System;
using Framework.Core.Identified;
using UnityEngine;

namespace Core
{
	[Serializable]
	public class IdentifiedProperty<T> : IIdentified where T : IIdentified
	{
		[SerializeField]
		private string _id;

		public string Id
		{
			get
			{
				return null;
			}
		}

		public IdentifiedProperty(string id)
		{
		}

		public IdentifiedProperty()
		{
		}
	}
}
