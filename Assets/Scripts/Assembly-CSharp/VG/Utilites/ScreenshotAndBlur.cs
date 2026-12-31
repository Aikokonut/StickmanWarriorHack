using UnityEngine;

namespace VG.Utilites
{
	public static class ScreenshotAndBlur
	{
		private class LinearBlur
		{
			private float _rSum;

			private float _gSum;

			private float _bSum;

			private Color[] _sourcePixels;

			private int _sourceWidth;

			private int _sourceHeight;

			private int _windowSize;

			public Texture2D Blur(Texture2D image, int radius, int iterations)
			{
				_windowSize = (radius << 1) | 1;
				_sourceWidth = image.width;
				_sourceHeight = image.height;
				_sourcePixels = image.GetPixels();
				if (iterations >= 1)
				{
					int num = iterations;
					while (true)
					{
						OneDimensialBlur(radius, horizontal: true);
						OneDimensialBlur(radius, horizontal: false);
						int num2 = num + -1;
						if (num == 1)
						{
							break;
						}
						num = num2;
					}
				}
				int width = image.width;
				int height = image.height;
				TextureFormat format = image.format;
				Texture2D texture2D = new Texture2D(width, height, format, mipChain: false);
				texture2D.SetPixels(_sourcePixels);
				texture2D.Apply();
				return texture2D;
			}

			private void OneDimensialBlur(int radius, bool horizontal)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				Color[] array = new Color[_sourceHeight * _sourceWidth];
				if (horizontal)
				{
					int sourceHeight = _sourceHeight;
					if (sourceHeight >= 1)
					{
						int num5 = _sourceWidth;
						int num6 = ~radius;
						int num7 = -radius;
						int num8 = 0;
						int num9 = sourceHeight;
						while (true)
						{
							_rSum = 0f;
							_gSum = 0f;
							_bSum = 0f;
							int num25;
							int num26;
							int num27;
							if (num5 >= 1)
							{
								int num10 = 0;
								int num11 = num;
								int sourceWidth;
								while (true)
								{
									float num15;
									float num16;
									float num17;
									if (num10 != 0)
									{
										Color pixelWithXCheck = GetPixelWithXCheck(num10 + num6, num8);
										Color pixelWithXCheck2 = GetPixelWithXCheck(num10 + radius, num8);
										float num12 = pixelWithXCheck2.b + (_bSum - pixelWithXCheck.b);
										float num13 = pixelWithXCheck2.r + (_rSum - pixelWithXCheck.r);
										float num14 = pixelWithXCheck2.g + (_gSum - pixelWithXCheck.g);
										_bSum = num12;
										_rSum = num13;
										_gSum = num14;
										num15 = num13;
										num16 = num14;
										num17 = num12;
									}
									else if (num7 > radius)
									{
										num15 = _rSum;
										num16 = _gSum;
										num17 = _bSum;
										num2 = num11;
									}
									else
									{
										int num18 = num7;
										float num20;
										float num21;
										float num22;
										while (true)
										{
											Color pixelWithXCheck3 = GetPixelWithXCheck(num18, num8);
											int num19 = num18 + 1;
											num20 = pixelWithXCheck3.r + _rSum;
											num21 = pixelWithXCheck3.g + _gSum;
											num22 = pixelWithXCheck3.b + _bSum;
											_rSum = num20;
											_gSum = num21;
											_bSum = num22;
											if (num19 > radius)
											{
												break;
											}
											num18 = num19;
										}
										num15 = num20;
										num16 = num21;
										num17 = num22;
									}
									int num23 = num10 + 1;
									float num24 = _windowSize;
									array[num10 + _sourceWidth * num8] = new Color(num15 / num24, num16 / num24, num17 / num24);
									sourceWidth = _sourceWidth;
									if (num23 >= sourceWidth)
									{
										break;
									}
									num10 = num23;
									num11 = num2;
								}
								num25 = _sourceHeight;
								num26 = sourceWidth;
								num27 = num2;
							}
							else
							{
								num25 = num9;
								num26 = num5;
								num27 = num;
							}
							int num28 = num8 + 1;
							if (num28 >= num25)
							{
								break;
							}
							num5 = num26;
							num8 = num28;
							num = num27;
							num9 = num25;
						}
					}
				}
				else
				{
					int sourceWidth2 = _sourceWidth;
					if (sourceWidth2 >= 1)
					{
						int num29 = _sourceHeight;
						int num30 = ~radius;
						int num31 = -radius;
						int num32 = 0;
						int num33 = sourceWidth2;
						while (true)
						{
							_rSum = 0f;
							_gSum = 0f;
							_bSum = 0f;
							int num49;
							int num50;
							int num51;
							if (num29 >= 1)
							{
								int num34 = 0;
								int num35 = num3;
								int sourceHeight2;
								while (true)
								{
									float num39;
									float num40;
									float num41;
									if (num34 != 0)
									{
										Color pixelWithYCheck = GetPixelWithYCheck(num32, num34 + num30);
										Color pixelWithYCheck2 = GetPixelWithYCheck(num32, num34 + radius);
										float num36 = pixelWithYCheck2.b + (_bSum - pixelWithYCheck.b);
										float num37 = pixelWithYCheck2.r + (_rSum - pixelWithYCheck.r);
										float num38 = pixelWithYCheck2.g + (_gSum - pixelWithYCheck.g);
										_bSum = num36;
										_rSum = num37;
										_gSum = num38;
										num39 = num37;
										num40 = num38;
										num41 = num36;
									}
									else if (num31 > radius)
									{
										num39 = _rSum;
										num40 = _gSum;
										num41 = _bSum;
										num4 = num35;
									}
									else
									{
										int num42 = num31;
										float num44;
										float num45;
										float num46;
										while (true)
										{
											Color pixelWithYCheck3 = GetPixelWithYCheck(num32, num42);
											int num43 = num42 + 1;
											num44 = pixelWithYCheck3.r + _rSum;
											num45 = pixelWithYCheck3.g + _gSum;
											num46 = pixelWithYCheck3.b + _bSum;
											_rSum = num44;
											_gSum = num45;
											_bSum = num46;
											if (num43 > radius)
											{
												break;
											}
											num42 = num43;
										}
										num39 = num44;
										num40 = num45;
										num41 = num46;
									}
									int num47 = num34 + 1;
									float num48 = _windowSize;
									array[num32 + _sourceWidth * num34] = new Color(num39 / num48, num40 / num48, num41 / num48);
									sourceHeight2 = _sourceHeight;
									if (num47 >= sourceHeight2)
									{
										break;
									}
									num34 = num47;
									num35 = num4;
								}
								num49 = _sourceWidth;
								num50 = sourceHeight2;
								num51 = num4;
							}
							else
							{
								num49 = num33;
								num50 = num29;
								num51 = num3;
							}
							int num52 = num32 + 1;
							if (num52 >= num49)
							{
								break;
							}
							num29 = num50;
							num32 = num52;
							num3 = num51;
							num33 = num49;
						}
					}
				}
				_sourcePixels = array;
			}

			private Color GetPixelWithXCheck(int x, int y)
			{
				Color result = default;
				int num;
				Color[] array;
				int num2;
				Color[] array2;
				if (x > 0)
				{
					int sourceWidth = _sourceWidth;
					Color[] sourcePixels = _sourcePixels;
					if (sourceWidth <= x)
					{
						num = sourceWidth + sourceWidth * y + -1;
						array = sourcePixels;
						goto IL_0064;
					}
					num2 = x + sourceWidth * y;
					array2 = sourcePixels;
				}
				else
				{
					array2 = _sourcePixels;
					num2 = _sourceWidth * y;
				}
				array = array2;
				num = num2;
				goto IL_0064;
				IL_0064:
				result.r = array[num].r;
				result.g = array[num].g;
				result.b = array[num].b;
				result.a = array[num].a;
				return result;
			}

			private Color GetPixelWithYCheck(int x, int y)
			{
				Color result = default;
				Color[] array;
				int num2;
				if (y > 0)
				{
					int sourceHeight = _sourceHeight;
					Color[] sourcePixels = _sourcePixels;
					int num = ((sourceHeight <= y) ? (x + _sourceWidth * (sourceHeight + -1)) : (x + _sourceWidth * y));
					array = sourcePixels;
					num2 = num;
				}
				else
				{
					array = _sourcePixels;
					num2 = x;
				}
				result.r = array[num2].r;
				result.g = array[num2].g;
				result.b = array[num2].b;
				result.a = array[num2].a;
				return result;
			}

			private void AddPixel(Color pixel)
			{
				float bSum = _bSum;
				float rSum = _rSum;
				float gSum = _gSum;
				_rSum = pixel.r + rSum;
				_gSum = pixel.g + gSum;
				_bSum = pixel.b + bSum;
			}

			private void SubstPixel(Color pixel)
			{
				float bSum = _bSum;
				float rSum = _rSum;
				float gSum = _gSum;
				_rSum = rSum - pixel.r;
				_gSum = gSum - pixel.g;
				_bSum = bSum - pixel.b;
			}

			private void ResetSum()
			{
				_rSum = 0f;
				_gSum = 0f;
				_bSum = 0f;
			}

			private Color CalcPixelFromSum()
			{
				float num = _windowSize;
				return new Color(_rSum / num, _gSum / num, _bSum / num);
			}
		}

		private static readonly LinearBlur _blur;

		public static Texture2D GetBlurred(this RenderTexture rt, int radius, int iterations)
		{
			LinearBlur blur = _blur;
			return blur.Blur(GetRTPixels(rt), radius, iterations);
		}

		public static Texture2D GetBlurred(this Texture2D texture, int radius, int iterations)
		{
			return _blur.Blur(texture, radius, iterations);
		}

		public static Texture2D GetScreenshot(this Camera camera, int downSample = 1)
		{
			int pixelWidth = camera.pixelWidth;
			return camera.GetScreenshot(pixelWidth / downSample, camera.pixelHeight / downSample);
		}

		public static Texture2D GetScreenshot(this Camera camera, int width, int height)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 24);
			RenderTexture targetTexture = camera.targetTexture;
			camera.targetTexture = temporary;
			camera.Render();
			camera.targetTexture = targetTexture;
			Texture2D rTPixels = GetRTPixels(temporary);
			RenderTexture.ReleaseTemporary(temporary);
			return rTPixels;
		}

		private static Texture2D GetRTPixels(RenderTexture rt)
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = rt;
			int width = rt.width;
			int height = rt.height;
			Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGB24, mipChain: false);
			int width2 = texture2D.width;
			Rect source = new Rect(0f, 0f, width2, texture2D.height);
			texture2D.ReadPixels(source, 0, 0);
			texture2D.Apply();
			RenderTexture.active = active;
			return texture2D;
		}

		static ScreenshotAndBlur()
		{
			LinearBlur blur = new LinearBlur();
			_blur = blur;
		}
	}
}
