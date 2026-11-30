using System;
using DevToDev.Core.External.Tools.Inject.Syntax;

namespace DevToDev.Core.External.Tools.Inject.Bindings
{
	internal sealed class Binding : IBinding
	{
		private object instance;

		public string Key { get; set; }

		public Type TargetType { get; set; }

		public BindingTypes BindingType { get; set; }

		public BindingScopes BindingScope { get; set; }

		public Func<IResolutionRoot, object> Expression { get; set; }

		public Binding(Type targetType, string key)
		{
		}

		public object Resolve(IResolutionRoot resolutionRoot)
		{
			return null;
		}

		public void Release()
		{
		}
	}
}
