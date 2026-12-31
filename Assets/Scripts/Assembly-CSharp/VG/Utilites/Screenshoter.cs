using System;
using System.IO;
using UnityEngine;

namespace VG.Utilites
{
	public class Screenshoter : MonoBehaviour
	{
		[SerializeField]
		private string _path = "Screenshots";

		[SerializeField]
		private int _superSize = 1;

		[SerializeField]
		private KeyCode _key = KeyCode.Print;

		[SerializeField]
		private bool _dontDestroyOnLoad;

		private void Awake()
		{
			if (_dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}

		private void Update()
		{
			KeyCode key = _key;
			if (Input.GetKeyDown(key))
			{
				if (!Directory.Exists(Application.dataPath + "/" + _path))
				{
					Directory.CreateDirectory(Application.dataPath + "/../" + _path);
				}
				ScreenCapture.CaptureScreenshot(Application.dataPath + "/../" + _path + "/" + DateTime.Now.ToString("yyyy_MM_dd hh-mm-ss") + "." + DateTime.Now.Millisecond + ".png", _superSize);
			}
		}
	}
}
