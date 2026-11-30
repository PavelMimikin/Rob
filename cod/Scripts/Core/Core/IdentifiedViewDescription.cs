using System;
using Framework.Core.Identified;

namespace Core
{
	[Serializable]
	public abstract class IdentifiedViewDescription<TDescription, TValue> : IIdentified where TDescription : IIdentified
	{
		public IdentifiedProperty<TDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public TValue Description { get; private set; }
	}
}
