using System.Collections.Generic;
using DevToDev.Core.External.Tools.Inject.Bindings;

namespace DevToDev.Core.External.Tools.Inject.Infrastructure
{
	internal class BindingIdentifiersEqualityComparer : IEqualityComparer<BindingIdentifier>
	{
		public bool Equals(BindingIdentifier x, BindingIdentifier y)
		{
			return false;
		}

		public int GetHashCode(BindingIdentifier obj)
		{
			return 0;
		}
	}
}
