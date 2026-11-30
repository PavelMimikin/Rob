using System;

namespace DevToDev.Core.External.Tools.Inject.Syntax
{
	internal interface IResolutionRoot
	{
		object Resolve(Type type, string key);
	}
}
