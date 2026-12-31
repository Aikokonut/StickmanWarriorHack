using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	public class PlayGamesHelperObject : MonoBehaviour
	{
		private static PlayGamesHelperObject instance = null;

		private static bool sIsDummy = false;

		private static List<Action> sQueue;

		private List<Action> localQueue = new List<Action>();

		private static bool sQueueEmpty;

		private static List<Action<bool>> sPauseCallbackList;

		private static List<Action<bool>> sFocusCallbackList;

		public static void CreateObject()
		{
			if (!(instance != null))
			{
				if (Application.isPlaying)
				{
					GameObject gameObject = new GameObject("PlayGames_QueueRunner");
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					instance = gameObject.AddComponent<PlayGamesHelperObject>();
				}
				else
				{
					PlayGamesHelperObject playGamesHelperObject = new PlayGamesHelperObject();
					instance = playGamesHelperObject;
					sIsDummy = true;
				}
			}
		}

		public void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}

		public void OnDisable()
		{
			if (instance == this)
			{
				instance = null;
			}
		}

		public static void RunCoroutine(IEnumerator action)
		{
			if (instance != null)
			{
				Action action2 = () =>
				{
					instance.StartCoroutine(action);
				};
				RunOnGameThread(action2);
			}
		}

		public static void RunOnGameThread(Action action)
		{
			if (action != null)
			{
				if (!sIsDummy)
				{
					lock (sQueue)
					{
						sQueue.Add(action);
						sQueueEmpty = false;
						return;
					}
				}
				return;
			}
			ArgumentNullException ex = new ArgumentNullException("action");
			throw ex;
		}

		public void Update()
		{
			if (sIsDummy || sQueueEmpty)
			{
				return;
			}
			localQueue.Clear();
			lock (sQueue)
			{
				localQueue.AddRange(sQueue);
				sQueue.Clear();
				sQueueEmpty = true;
			}
			for (int i = 0; localQueue.Count > i; i++)
			{
				try
				{
					localQueue[i]();
				}
				catch (Exception ex)
				{
					Logger.e("Exception in PlayGamesHelperObject.Update: " + ex.Message);
				}
			}
		}

		public void OnApplicationFocus(bool focused)
		{
			List<Action<bool>> list = sFocusCallbackList;
			if (list == null)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				try
				{
					list[i](focused);
				}
				catch (Exception ex)
				{
					Logger.e("Exception in OnApplicationFocus:" + ex.Message + "\n" + ex.StackTrace);
				}
			}
		}

		public void OnApplicationPause(bool paused)
		{
			List<Action<bool>> list = sPauseCallbackList;
			if (list == null)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				try
				{
					list[i](paused);
				}
				catch (Exception ex)
				{
					Logger.e("Exception in OnApplicationPause:" + ex.Message + "\n" + ex.StackTrace);
				}
			}
		}

		public static void AddFocusCallback(Action<bool> callback)
		{
			if (!sFocusCallbackList.Contains(callback))
			{
				sFocusCallbackList.Add(callback);
			}
		}

		public static bool RemoveFocusCallback(Action<bool> callback)
		{
			return sFocusCallbackList.Remove(callback);
		}

		public static void AddPauseCallback(Action<bool> callback)
		{
			if (!sPauseCallbackList.Contains(callback))
			{
				sPauseCallbackList.Add(callback);
			}
		}

		public static bool RemovePauseCallback(Action<bool> callback)
		{
			return sPauseCallbackList.Remove(callback);
		}

		static PlayGamesHelperObject()
		{
			List<Action> list = new List<Action>();
			sQueue = list;
			sQueueEmpty = true;
			List<Action<bool>> list2 = new List<Action<bool>>();
			sPauseCallbackList = list2;
			List<Action<bool>> list3 = new List<Action<bool>>();
			sFocusCallbackList = list3;
		}
	}
}
