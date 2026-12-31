using System;
using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
	public class OperationQueue
	{
		private Operation _current;

		private readonly Queue<Operation> _operations = new Queue<Operation>();

		public void Append(Operation operation)
		{
			string message;
			if (operation != null)
			{
				if (!operation.IsBusy)
				{
					_operations.Enqueue(operation);
					NextOperation();
					return;
				}
				message = "Can't add a busy operation to queue!";
			}
			else
			{
				message = "Can't add an operation to queue. The operation is null!";
			}
			Debug.LogWarning(message);
		}

		private void NextOperation()
		{
			long bits = 0L;
			if (_current == null)
			{
				Queue<Operation> operations = _operations;
				if (operations.Count != 0)
				{
					operations.Dequeue();
					_current = __Rewind.Reference<Operation>(bits);
					Operation current = _current;
					Action value = OnOperationFinished;
					current.Finished += value;
					Operation current2 = _current;
					current2.Start();
				}
			}
		}

		private void OnOperationFinished()
		{
			Operation current = _current;
			Action value = OnOperationFinished;
			current.Finished -= value;
			_current = null;
			NextOperation();
		}
	}
}
