using System;
using Framework.Core.Identified;
using UnityEngine;

namespace Core;

[Serializable]
public abstract class IdentifiedViewDescription<TDescription, TValue> : IIdentified where TDescription : IIdentified
{
	[field: SerializeField]
	public IdentifiedProperty<TDescription> Identified { get; private set; }

	public string Id => null;

	[field: SerializeField]
	public TValue Description { get; private set; }
}
