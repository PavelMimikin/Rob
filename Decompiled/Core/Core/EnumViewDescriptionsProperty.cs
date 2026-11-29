using System;
using UnityEngine;

namespace Core;

[Serializable]
public class EnumViewDescriptionsProperty<T> where T : EnumViewDescriptions
{
	[SerializeField]
	private string _guid;

	public string Guid => null;

	public EnumViewDescriptionsProperty()
	{
	}

	public EnumViewDescriptionsProperty(string guid)
	{
	}
}
