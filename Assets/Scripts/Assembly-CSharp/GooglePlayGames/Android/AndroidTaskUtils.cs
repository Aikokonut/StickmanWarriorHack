using System;
using UnityEngine;

namespace GooglePlayGames.Android
{
	internal class AndroidTaskUtils
	{
		private class TaskOnCompleteProxy<T> : AndroidJavaProxy
		{
			private Action<T> mCallback;

			public TaskOnCompleteProxy(Action<T> callback)
				: base("com/google/android/gms/tasks/OnCompleteListener")
			{
				mCallback = callback;
			}

			public void onComplete(T result)
			{
				__Rewind.Note("12 part(s) of this method were not recovered: runtime helper Box not translated; Klass value used as data (%428 Load); Alloca value used as data (%264 Sub); Klass value used as data (%864 Load)");
				long bits = __Rewind.Opaque<long>("__Box(__klass(), __alloca())");
				if (__Rewind.Reference<object>(bits) is IDisposable)
				{
					long num = __Rewind.Opaque<long>("__Box(__klass(), __alloca())");
					IDisposable disposable2;
					if (num != 0L)
					{
						IDisposable disposable = __Rewind.Reference<object>(num) as IDisposable;
						disposable2 = disposable;
					}
					else
					{
						disposable2 = null;
					}
					IDisposable disposable3 = disposable2;
					Action<T> action = mCallback;
					try
					{
						if (!typeof(T).IsValueType)
						{
						}
						action(__Rewind.Opaque<T>("__sharedpassed()"));
						return;
					}
					finally
					{
						disposable3?.Dispose();
					}
				}
				long num2 = __Rewind.Opaque<long>("__sharedarg()");
				Action<T> action2 = mCallback;
				__Rewind.Effect("__Memcpy(__alloca(), (Type.GetTypeFromHandle(typeof(T)).get_IsValueType() ? m25 : __frame()), sizeof(T))");
				if (!typeof(T).IsValueType)
				{
				}
				action2(__Rewind.Opaque<T>("__sharedpassed()"));
			}
		}

		private class TaskOnSuccessProxy<T> : AndroidJavaProxy
		{
			private Action<T> mCallback;

			private bool mDisposeResult;

			public TaskOnSuccessProxy(Action<T> callback, bool disposeResult)
				: base("com/google/android/gms/tasks/OnSuccessListener")
			{
				mCallback = callback;
				mDisposeResult = disposeResult;
			}

			public void onSuccess(T result)
			{
				__Rewind.Note("13 part(s) of this method were not recovered: runtime helper Box not translated; Klass value used as data (%428 Load); Alloca value used as data (%264 Sub); Klass value used as data (%877 Load)");
				long bits = __Rewind.Opaque<long>("__Box(__klass(), __alloca())");
				if (__Rewind.Reference<object>(bits) is IDisposable)
				{
					if (mDisposeResult)
					{
						long num = __Rewind.Opaque<long>("__Box(__klass(), __alloca())");
						IDisposable disposable2;
						if (num != 0L)
						{
							IDisposable disposable = __Rewind.Reference<object>(num) as IDisposable;
							disposable2 = disposable;
						}
						else
						{
							disposable2 = null;
						}
						IDisposable disposable3 = disposable2;
						Action<T> action = mCallback;
						try
						{
							if (!typeof(T).IsValueType)
							{
							}
							action(__Rewind.Opaque<T>("__sharedpassed()"));
							return;
						}
						finally
						{
							disposable3?.Dispose();
						}
					}
					long num2 = __Rewind.Opaque<long>("__sharedarg()");
				}
				else
				{
					long num2 = __Rewind.Opaque<long>("__sharedarg()");
				}
				Action<T> action2 = mCallback;
				__Rewind.Effect("__Memcpy(__alloca(), (Type.GetTypeFromHandle(typeof(T)).get_IsValueType() ? m25 : __frame()), sizeof(T))");
				if (!typeof(T).IsValueType)
				{
				}
				action2(__Rewind.Opaque<T>("__sharedpassed()"));
			}
		}

		private class TaskOnFailedProxy : AndroidJavaProxy
		{
			private Action<AndroidJavaObject> mCallback;

			public TaskOnFailedProxy(Action<AndroidJavaObject> callback)
				: base("com/google/android/gms/tasks/OnFailureListener")
			{
				mCallback = callback;
			}

			public void onFailure(AndroidJavaObject exception)
			{
				Action<AndroidJavaObject> action = mCallback;
				using (exception)
				{
					action(exception);
				}
			}
		}

		private AndroidTaskUtils()
		{
		}

		public static void AddOnSuccessListener<T>(AndroidJavaObject task, Action<T> callback)
		{
			long num = 0L;
			object[] array = new object[1];
			TaskOnSuccessProxy<T> taskOnSuccessProxy = new TaskOnSuccessProxy<T>(callback, disposeResult: true);
			array[0] = taskOnSuccessProxy;
			task.Call<AndroidJavaObject>("addOnSuccessListener", array);
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}

		public static void AddOnSuccessListener<T>(AndroidJavaObject task, bool disposeResult, Action<T> callback)
		{
			long num = 0L;
			object[] array = new object[1];
			TaskOnSuccessProxy<T> taskOnSuccessProxy = new TaskOnSuccessProxy<T>(callback, disposeResult);
			array[0] = taskOnSuccessProxy;
			task.Call<AndroidJavaObject>("addOnSuccessListener", array);
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}

		public static void AddOnFailureListener(AndroidJavaObject task, Action<AndroidJavaObject> callback)
		{
			long num = 0L;
			object[] array = new object[1];
			TaskOnFailedProxy taskOnFailedProxy = new TaskOnFailedProxy(callback);
			array[0] = taskOnFailedProxy;
			task.Call<AndroidJavaObject>("addOnFailureListener", array);
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}

		public static void AddOnCompleteListener<T>(AndroidJavaObject task, Action<T> callback)
		{
			long num = 0L;
			object[] array = new object[1];
			TaskOnCompleteProxy<T> taskOnCompleteProxy = new TaskOnCompleteProxy<T>(callback);
			array[0] = taskOnCompleteProxy;
			task.Call<AndroidJavaObject>("addOnCompleteListener", array);
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}
	}
}
