using System;

namespace DevToDev.Core.External.Tools.Inject.Exceptions
{
	internal static class ExceptionFormatter
	{
		public static string ModulesWithNullOrEmptyNamesAreNotSupported(Type type)
		{
			return null;
		}

		public static string BindingWithSameTargetTypeAlreadyBound(Type type)
		{
			return null;
		}

		public static string ModuleWithSameNameIsAlreadyLoaded(IInjectModule newModule, IInjectModule existingModule)
		{
			return null;
		}

		public static string NoSuchTargetTypeRegistered(Type targetType)
		{
			return null;
		}

		public static string CouldNotResolveBinding(Type type)
		{
			return null;
		}

		public static string BindingNotFound(Type type, string key)
		{
			return null;
		}
	}
}
