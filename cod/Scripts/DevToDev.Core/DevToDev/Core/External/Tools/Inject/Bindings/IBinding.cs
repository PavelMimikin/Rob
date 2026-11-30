using System;
using DevToDev.Core.External.Tools.Inject.Syntax;

namespace DevToDev.Core.External.Tools.Inject.Bindings
{
	internal interface IBinding
	{
		string Key { get; set; }

		Type TargetType { get; set; }

		BindingTypes BindingType { get; set; }

		BindingScopes BindingScope { get; set; }

		Func<IResolutionRoot, object> Expression { get; set; }

		object Resolve(IResolutionRoot resolutionRoot);

		void Release();
	}
}
