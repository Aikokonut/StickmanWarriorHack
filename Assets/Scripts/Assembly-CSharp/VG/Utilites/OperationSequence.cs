using System;
using System.Collections.Generic;

namespace VG.Utilites
{
	public class OperationSequence : Operation
	{
		private readonly Action _onComplete;

		private Operation _current;

		private readonly Queue<Operation> _operations;

		public static Operation CreateOperation(IEnumerable<Operation> operations, Action onComplete = null)
		{
			return new OperationSequence(operations, onComplete);
		}

		public static void Start(IEnumerable<Operation> operations, Action onComplete = null)
		{
			OperationSequence operationSequence = new OperationSequence(operations, onComplete);
			operationSequence.Start();
		}

		private OperationSequence(IEnumerable<Operation> operations, Action onComplete = null)
		{
			_onComplete = onComplete;
			Queue<Operation> operations2 = new Queue<Operation>(operations);
			_operations = operations2;
		}

		public override void Start()
		{
			base.Start();
			NextOperation();
		}

		private void NextOperation()
		{
			long bits = 0L;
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
			else
			{
				Finish();
				_onComplete?.Invoke();
			}
		}

		private void OnOperationFinished()
		{
			Operation current = _current;
			Action value = OnOperationFinished;
			current.Finished -= value;
			NextOperation();
		}
	}
}
