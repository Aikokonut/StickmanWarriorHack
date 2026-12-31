using System;
using System.Runtime.CompilerServices;
using GooglePlayGames.BasicApi.Nearby;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	public class NearbyHelperObject : MonoBehaviour
	{
		private static NearbyHelperObject instance;

		private static double mAdvertisingRemaining;

		private static double mDiscoveryRemaining;

		private static INearbyConnectionClient mClient;

		public static void CreateObject(INearbyConnectionClient client)
		{
			if (!(instance != null))
			{
				mClient = client;
				NearbyHelperObject nearbyHelperObject2;
				if (Application.isPlaying)
				{
					GameObject gameObject = new GameObject("PlayGames_NearbyHelper");
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					NearbyHelperObject nearbyHelperObject = gameObject.AddComponent<NearbyHelperObject>();
					nearbyHelperObject2 = nearbyHelperObject;
				}
				else
				{
					NearbyHelperObject nearbyHelperObject3 = new NearbyHelperObject();
					nearbyHelperObject2 = nearbyHelperObject3;
				}
				instance = nearbyHelperObject2;
			}
		}

		private static double ToSeconds(TimeSpan? span)
		{
			if (span.HasValue)
			{
				TimeSpan value = span.Value;
				if (!(value.TotalSeconds < 0.0))
				{
					return value.TotalSeconds;
				}
			}
			return 0.0;
		}

		public static void StartAdvertisingTimer(TimeSpan? span)
		{
			double num = ToSeconds(span);
			mAdvertisingRemaining = num;
		}

		public static void StartDiscoveryTimer(TimeSpan? span)
		{
			double num = ToSeconds(span);
			mDiscoveryRemaining = num;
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

		public void Update()
		{
			double num = mAdvertisingRemaining;
			if (0.0 < num)
			{
				float deltaTime = Time.deltaTime;
				if ((mAdvertisingRemaining = num - (double)deltaTime) < 0.0)
				{
					INearbyConnectionClient nearbyConnectionClient = mClient;
					nearbyConnectionClient.StopAdvertising();
				}
			}
			double num2 = mDiscoveryRemaining;
			if (0.0 < num2)
			{
				float deltaTime2 = Time.deltaTime;
				if ((mDiscoveryRemaining = num2 - (double)deltaTime2) < 0.0)
				{
					INearbyConnectionClient nearbyConnectionClient2 = mClient;
					string serviceId = nearbyConnectionClient2.GetServiceId();
					nearbyConnectionClient2.StopDiscovery(serviceId);
				}
			}
		}
	}
}
