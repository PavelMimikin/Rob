using DevToDev.Core.External.Tools.Inject.Bindings;

namespace DevToDev.Core.External.Tools.Inject.Syntax
{
	internal interface IBindingRoot : IFluentSyntax
	{
		void AddBinding(IBinding binding);
	}
}
