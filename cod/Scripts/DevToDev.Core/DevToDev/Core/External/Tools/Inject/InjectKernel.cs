using System;
using System.Collections.Generic;
using DevToDev.Core.External.Tools.Inject.Bindings;
using DevToDev.Core.External.Tools.Inject.Syntax;

namespace DevToDev.Core.External.Tools.Inject
{
	internal class InjectKernel : IInjectKernel, IResolutionRoot, IBindingRoot, IFluentSyntax
	{
		private readonly object kernelLockObject;

		private readonly Dictionary<string, IInjectModule> kernelModules;

		private readonly Dictionary<BindingIdentifier, IBinding> kernelBindings;

		public InjectKernel(params IInjectModule[] modules)
		{
		}

		public void Load(params IInjectModule[] modules)
		{
		}

		public object Resolve(Type type, string key = null)
		{
			return null;
		}

		public void AddBinding(IBinding binding)
		{
		}

		public void ReleaseHostedObjects()
		{
		}

		Type IFluentSyntax.GetType()
		{
			return null;
		}
	}
}
