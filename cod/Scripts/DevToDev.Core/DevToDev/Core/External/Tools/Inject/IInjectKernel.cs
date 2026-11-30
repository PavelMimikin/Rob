using DevToDev.Core.External.Tools.Inject.Syntax;

namespace DevToDev.Core.External.Tools.Inject
{
	internal interface IInjectKernel : IResolutionRoot, IBindingRoot, IFluentSyntax
	{
		void Load(params IInjectModule[] module);

		void ReleaseHostedObjects();
	}
}
