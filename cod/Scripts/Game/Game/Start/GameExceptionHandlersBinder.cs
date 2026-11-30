using System;
using Game.Global;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Game.Start
{
	public class GameExceptionHandlersBinder
	{
		private readonly EndGameModel _endGameModel;

		private readonly GameErrorHandler _errorHandler;

		public GameExceptionHandlersBinder(EndGameModel endGameModel, GameErrorHandler errorHandler)
		{
		}

		public void Bind()
		{
		}

		public void Unbind()
		{
		}

		private void ResourceManagerExceptionHandler(AsyncOperationHandle asyncOperationHandle, Exception exception)
		{
		}

		private void HandleExceptions(string condition, string stacktrace, LogType type)
		{
		}
	}
}
