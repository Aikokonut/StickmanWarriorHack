using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("Layout/Extensions/Flow Layout Group")]
	public class FlowLayoutGroup : LayoutGroup
	{
		public enum Axis
		{
			Horizontal,
			Vertical
		}

		public float SpacingX;

		public float SpacingY;

		public bool ExpandHorizontalSpacing;

		public bool ChildForceExpandWidth;

		public bool ChildForceExpandHeight;

		public bool invertOrder;

		private float _layoutHeight;

		private float _layoutWidth;

		[SerializeField]
		protected Axis m_StartAxis;

		private readonly IList<RectTransform> _itemList = new List<RectTransform>();

		public Axis startAxis
		{
			get
			{
				return m_StartAxis;
			}
			set
			{
				//IL_0021: Expected I4, but got I8
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%202 Add)");
				SetProperty(ref m_StartAxis, (Axis)__Rewind.Opaque<long>("__frame()"));
			}
		}

		protected bool IsCenterAlign
		{
			get
			{
				TextAnchor textAnchor = m_ChildAlignment;
				return (byte)((((uint)textAnchor < 8u) ? 1u : 0u) & (uint)(byte)(146u >> (int)textAnchor)) != 0;
			}
		}

		protected bool IsRightAlign
		{
			get
			{
				TextAnchor textAnchor = m_ChildAlignment;
				return (byte)((((uint)textAnchor < 9u) ? 1u : 0u) & (uint)(byte)(292u >> (int)textAnchor)) != 0;
			}
		}

		protected bool IsMiddleAlign => (uint)(m_ChildAlignment + -3) < 3u;

		protected bool IsLowerAlign => (uint)(m_ChildAlignment + -6) < 3u;

		public override void CalculateLayoutInputHorizontal()
		{
			if (m_StartAxis != Axis.Horizontal)
			{
				_layoutWidth = SetLayout(0, layoutInput: true);
				return;
			}
			base.CalculateLayoutInputHorizontal();
			float greatestMinimumChildWidth = GetGreatestMinimumChildWidth();
			int left = m_Padding.left;
			SetLayoutInputForAxis(greatestMinimumChildWidth + (float)left + (float)m_Padding.right, -1f, -1f, 0);
		}

		public override void SetLayoutHorizontal()
		{
			SetLayout(0, layoutInput: false);
		}

		public override void SetLayoutVertical()
		{
			SetLayout(1, layoutInput: false);
		}

		public override void CalculateLayoutInputVertical()
		{
			if (m_StartAxis != Axis.Horizontal)
			{
				base.CalculateLayoutInputHorizontal();
				float greatestMinimumChildHeigth = GetGreatestMinimumChildHeigth();
				int bottom = m_Padding.bottom;
				SetLayoutInputForAxis(greatestMinimumChildHeigth + (float)bottom + (float)m_Padding.top, -1f, -1f, 1);
			}
			else
			{
				_layoutHeight = SetLayout(1, layoutInput: true);
			}
		}

		public float SetLayout(int axis, bool layoutInput)
		{
			long num = 0L;
			Rect rect = rectTransform.rect;
			Rect rect2 = rectTransform.rect;
			Axis axis2 = m_StartAxis;
			float num2;
			float num3;
			float num4;
			float num5;
			float num6;
			float num7;
			float num10;
			float num11;
			float num12;
			float num13;
			float num14;
			float num15;
			int num16;
			if (axis2 != Axis.Vertical)
			{
				if (axis2 != Axis.Horizontal)
				{
					num2 = 0f;
					num3 = 0f;
					num4 = 0f;
					num5 = 0f;
					num6 = 0f;
					num7 = 0f;
					goto IL_0199;
				}
				int left = m_Padding.left;
				int right = m_Padding.right;
				RectOffset rectOffset = m_Padding;
				int num8;
				int num9;
				if (2u >= (uint)(m_ChildAlignment + -6))
				{
					num8 = rectOffset.bottom;
					num9 = m_Padding.top;
				}
				else
				{
					num8 = rectOffset.top;
					num9 = m_Padding.bottom;
				}
				num10 = right;
				num11 = SpacingX;
				num12 = SpacingY;
				num13 = num8;
				num14 = rect2.width - (float)left;
				num15 = rect.height;
				num16 = num9;
			}
			else
			{
				int top = m_Padding.top;
				int bottom = m_Padding.bottom;
				TextAnchor textAnchor = m_ChildAlignment;
				int num17;
				int num18;
				if (8u >= (uint)textAnchor && ((1 << (int)textAnchor) & 0x124) != 0)
				{
					num17 = m_Padding.right;
					num18 = m_Padding.left;
				}
				else
				{
					num17 = m_Padding.left;
					num18 = m_Padding.right;
				}
				num10 = bottom;
				num13 = num17;
				num12 = SpacingX;
				num11 = SpacingY;
				num14 = rect.height - (float)top;
				num15 = rect2.width;
				num16 = num18;
			}
			num4 = num14 - num10;
			num2 = num16;
			num3 = num12;
			num5 = num11;
			num6 = num13;
			num7 = num15;
			goto IL_0199;
			IL_0530:
			Axis axis3 = m_StartAxis;
			float num19;
			float num20;
			float num21;
			float num22;
			float num23;
			if (axis3 != Axis.Vertical)
			{
				if (axis3 == Axis.Horizontal)
				{
					TextAnchor textAnchor2 = m_ChildAlignment;
					float yOffset;
					if (2u >= (uint)(textAnchor2 + -6))
					{
						yOffset = rect.height - num19 - num20;
					}
					else
					{
						yOffset = ((2u < (uint)(textAnchor2 + -3)) ? num19 : (num19 + (rect.height * 0.5f - _layoutHeight * 0.5f)));
					}
					bool childForceExpandWidth = ChildForceExpandWidth;
					LayoutRow(null, num21 - num5, num20, num4 - (childForceExpandWidth ? 0f : num5), m_Padding.left, yOffset, axis);
					num22 = num20;
					num23 = num19;
				}
				else
				{
					num22 = num20;
					num23 = num19;
				}
			}
			else
			{
				TextAnchor textAnchor3 = m_ChildAlignment;
				float xOffset;
				if (8u >= (uint)textAnchor3)
				{
					int num24 = 1 << (int)textAnchor3;
					if ((num24 & 0x92) != 0)
					{
						xOffset = num19 + (rect2.width * 0.5f - _layoutWidth * 0.5f);
					}
					else
					{
						xOffset = (((num24 & 0x124) == 0) ? num19 : (rect2.width - num19 - num20));
					}
				}
				else
				{
					xOffset = num19;
				}
				bool childForceExpandHeight = ChildForceExpandHeight;
				LayoutCol(null, num20, num21 - num5, num4 - (childForceExpandHeight ? 0f : num5), xOffset, m_Padding.top, axis);
				num22 = num20;
				num23 = num19;
			}
			goto IL_06a2;
			IL_06a2:
			IList<RectTransform> itemList = _itemList;
			itemList.Clear();
			float num25 = num2 + (num22 + num23);
			if (layoutInput)
			{
				SetLayoutInputForAxis(num25, num25, -1f, axis);
			}
			return num25;
			IL_0199:
			List<RectTransform> list = rectChildren;
			if (list.Count >= 1)
			{
				float num26 = num7 * 0.5f;
				List<RectTransform> list2 = list;
				float num27 = 0f;
				float num28 = num6;
				float num29 = 0f;
				float num30 = num3;
				int num31 = 0;
				float num38;
				float num42;
				float num43;
				while (true)
				{
					_ = list2[num31];
					Axis axis4 = m_StartAxis;
					int index;
					List<RectTransform> list4;
					float num32;
					long bits;
					float num33;
					if (axis4 != Axis.Vertical)
					{
						if (axis4 == Axis.Horizontal)
						{
							List<RectTransform> list5;
							if (invertOrder)
							{
								List<RectTransform> list3 = rectChildren;
								if (2u >= (uint)(m_ChildAlignment + -6))
								{
									index = list3.Count + ~num31;
									list4 = list3;
									goto IL_02e4;
								}
								list5 = list3;
							}
							else
							{
								list5 = rectChildren;
							}
							list4 = list5;
							index = num31;
							goto IL_02e4;
						}
						num32 = 0f;
						bits = num;
						num33 = 0f;
						goto IL_0346;
					}
					int index2;
					if (invertOrder)
					{
						TextAnchor textAnchor4 = m_ChildAlignment;
						if (8u < (uint)textAnchor4)
						{
							index2 = num31;
						}
						else
						{
							index2 = ((((1 << (int)textAnchor4) & 0x124) == 0) ? num31 : (rectChildren.Count + ~num31));
						}
					}
					else
					{
						index2 = num31;
					}
					_ = rectChildren[index2];
					float preferredSize = LayoutUtility.GetPreferredSize(__Rewind.Reference<RectTransform>(num), 1);
					bool flag = preferredSize < num4;
					float num34 = preferredSize;
					int axis5 = 0;
					goto IL_030d;
					IL_030d:
					num32 = ((!flag) ? num4 : num34);
					long num35 = num;
					float preferredSize2 = LayoutUtility.GetPreferredSize(__Rewind.Reference<RectTransform>(num35), axis5);
					num33 = ((!(preferredSize2 < num4)) ? num4 : preferredSize2);
					bits = num35;
					goto IL_0346;
					IL_02e4:
					_ = list4[index];
					float preferredSize3 = LayoutUtility.GetPreferredSize(__Rewind.Reference<RectTransform>(num), 0);
					flag = preferredSize3 < num4;
					num34 = preferredSize3;
					axis5 = 1;
					goto IL_030d;
					IL_049c:
					IList<RectTransform> itemList2 = _itemList;
					itemList2.Add(__Rewind.Reference<RectTransform>(bits));
					List<RectTransform> list6 = rectChildren;
					int count = list6.Count;
					float num37;
					float num36 = num32 + num37;
					float num39;
					num38 = ((!(num39 < num33)) ? num39 : num33);
					int num40 = num31 + 1;
					float num41 = ((num31 >= count + -1) ? -0f : num5);
					num42 = num36 + num41;
					if (num40 >= count)
					{
						break;
					}
					list2 = list6;
					num27 = num42;
					num28 = num43;
					num29 = num38;
					float num44;
					num30 = num44;
					num31 = num40;
					continue;
					IL_0346:
					float num45 = num27 + num32;
					float num47;
					if (num4 < num45)
					{
						if (!layoutInput)
						{
							float num46 = num27 - num5;
							Axis axis6 = m_StartAxis;
							if (axis6 != Axis.Vertical)
							{
								if (axis6 != Axis.Horizontal)
								{
									num47 = num30;
									goto IL_046c;
								}
								TextAnchor textAnchor5 = m_ChildAlignment;
								LayoutRow(yOffset: (2u >= (uint)(textAnchor5 + -6)) ? (num7 - num28 - num29) : ((2u < (uint)(textAnchor5 + -3)) ? num28 : (num28 + (num26 + _layoutHeight * -0.5f))), contents: null, rowWidth: num46, rowHeight: num29, maxWidth: num4, xOffset: m_Padding.left, axis: axis);
							}
							else
							{
								TextAnchor textAnchor6 = m_ChildAlignment;
								float xOffset2;
								if (8u >= (uint)textAnchor6)
								{
									int num48 = 1 << (int)textAnchor6;
									if ((num48 & 0x92) != 0)
									{
										xOffset2 = num28 + (num26 + _layoutWidth * -0.5f);
									}
									else
									{
										xOffset2 = (((num48 & 0x124) == 0) ? num28 : (num7 - num28 - num29));
									}
								}
								else
								{
									xOffset2 = num28;
								}
								LayoutCol(null, num29, num46, num4, xOffset2, m_Padding.top, axis);
							}
							num47 = num3;
						}
						else
						{
							num47 = num30;
						}
						goto IL_046c;
					}
					num39 = num29;
					num37 = num27;
					num43 = num28;
					num44 = num30;
					goto IL_049c;
					IL_046c:
					IList<RectTransform> itemList3 = _itemList;
					itemList3.Clear();
					float num49 = num29 + num28;
					num43 = num47 + num49;
					num39 = 0f;
					num37 = 0f;
					num44 = num47;
					goto IL_049c;
				}
				if (!layoutInput)
				{
					num19 = num43;
					num20 = num38;
					num21 = num42;
					goto IL_0530;
				}
				num22 = num38;
				num23 = num43;
			}
			else
			{
				if (!layoutInput)
				{
					num19 = num6;
					num20 = 0f;
					num21 = 0f;
					goto IL_0530;
				}
				num22 = 0f;
				num23 = num6;
			}
			goto IL_06a2;
		}

		private float CalculateRowVerticalOffset(float groupHeight, float yOffset, float currentRowHeight)
		{
			TextAnchor textAnchor = m_ChildAlignment;
			if (2u >= (uint)(textAnchor + -6))
			{
				return groupHeight - yOffset - currentRowHeight;
			}
			if (2u >= (uint)(textAnchor + -3))
			{
				return groupHeight * 0.5f - _layoutHeight * 0.5f + yOffset;
			}
			return yOffset;
		}

		private float CalculateColHorizontalOffset(float groupWidth, float xOffset, float currentColWidth)
		{
			TextAnchor textAnchor = m_ChildAlignment;
			if (8u >= (uint)textAnchor)
			{
				int num = 1 << (int)textAnchor;
				if ((num & 0x92) == 0)
				{
					if ((num & 0x124) != 0)
					{
						return groupWidth - xOffset - currentColWidth;
					}
					return xOffset;
				}
				return groupWidth * 0.5f - _layoutWidth * 0.5f + xOffset;
			}
			return xOffset;
		}

		protected void LayoutRow(IList<RectTransform> contents, float rowWidth, float rowHeight, float maxWidth, float xOffset, float yOffset, int axis)
		{
			float num3;
			float num4;
			if (ChildForceExpandWidth)
			{
				IList<RectTransform> itemList = _itemList;
				float num = maxWidth - rowWidth;
				float num2 = itemList.Count;
				num3 = num / num2;
				num4 = xOffset;
				goto IL_007c;
			}
			TextAnchor textAnchor = m_ChildAlignment;
			float num6;
			if (8u >= (uint)textAnchor)
			{
				int num5 = 1 << (int)textAnchor;
				float num7;
				if ((num5 & 0x92) == 0)
				{
					if ((num5 & 0x124) == 0)
					{
						num6 = xOffset;
						goto IL_0212;
					}
					num7 = maxWidth - rowWidth;
				}
				else
				{
					num7 = (maxWidth - rowWidth) * 0.5f;
				}
				num6 = num7 + xOffset;
			}
			else
			{
				num6 = xOffset;
			}
			goto IL_0212;
			IL_0212:
			float num11;
			float num12;
			float num13;
			if (ExpandHorizontalSpacing)
			{
				IList<RectTransform> itemList2 = _itemList;
				int count = itemList2.Count;
				IList<RectTransform> itemList3 = _itemList;
				float num8 = (maxWidth - rowWidth) / (float)(count + -1);
				if (itemList3.Count >= 2)
				{
					TextAnchor textAnchor2 = m_ChildAlignment;
					if (8u >= (uint)textAnchor2)
					{
						int num9 = 1 << (int)textAnchor2;
						if ((num9 & 0x92) == 0)
						{
							if ((num9 & 0x124) != 0)
							{
								IList<RectTransform> itemList4 = _itemList;
								float num10 = num8 * (float)(itemList4.Count + -1);
								num11 = num6 - num10;
								num12 = 0f;
								num13 = num8;
							}
							else
							{
								num12 = 0f;
								num13 = num8;
								num11 = num6;
							}
						}
						else
						{
							IList<RectTransform> itemList5 = _itemList;
							float num14 = itemList5.Count + -1;
							float num15 = num8 * -0.5f * num14;
							num11 = num6 + num15;
							num12 = 0f;
							num13 = num8;
						}
					}
					else
					{
						num12 = 0f;
						num13 = num8;
						num11 = num6;
					}
				}
				else
				{
					num12 = 0f;
					num13 = num8;
					num11 = num6;
				}
				goto IL_008a;
			}
			num3 = 0f;
			num4 = num6;
			goto IL_007c;
			IL_007c:
			num12 = num3;
			num13 = 0f;
			num11 = num4;
			goto IL_008a;
			IL_008a:
			IList<RectTransform> itemList6 = _itemList;
			float num16 = num11;
			int num17 = 0;
			while (itemList6.Count > num17)
			{
				int index;
				if (2u >= (uint)(m_ChildAlignment + -6))
				{
					IList<RectTransform> itemList7 = _itemList;
					index = itemList7.Count + ~num17;
				}
				else
				{
					index = num17;
				}
				IList<RectTransform> itemList8 = _itemList;
				RectTransform rect = itemList8[index];
				float num18 = num12 + LayoutUtility.GetPreferredSize(rect, 0);
				float preferredSize = LayoutUtility.GetPreferredSize(rect, 1);
				TextAnchor textAnchor3 = m_ChildAlignment;
				float num19 = (ChildForceExpandHeight ? rowHeight : preferredSize);
				float num20 = ((!(num18 < maxWidth)) ? maxWidth : num18);
				float num21 = rowHeight - num19;
				float num22;
				if (2u >= (uint)(textAnchor3 + -3))
				{
					num22 = num21 * 0.5f + yOffset;
				}
				else
				{
					num22 = ((2u >= (uint)(textAnchor3 + -6)) ? (num21 + yOffset) : yOffset);
				}
				float num23 = num16 + ((!(!ExpandHorizontalSpacing | (num17 == 0))) ? num13 : -0f);
				float pos;
				float size;
				int axis2;
				if (axis != 0)
				{
					pos = num22;
					size = num19;
					axis2 = 1;
				}
				else
				{
					pos = num23;
					size = num20;
					axis2 = 0;
				}
				SetChildAlongAxis(rect, axis2, pos, size);
				IList<RectTransform> itemList9 = _itemList;
				float num25;
				if (itemList9.Count + -1 > num17)
				{
					float num24 = num20 + SpacingX;
					num25 = num23 + num24;
				}
				else
				{
					num25 = num23;
				}
				itemList6 = _itemList;
				num17++;
				num16 = num25;
			}
		}

		protected void LayoutCol(IList<RectTransform> contents, float colWidth, float colHeight, float maxHeight, float xOffset, float yOffset, int axis)
		{
			float num3;
			float num4;
			if (ChildForceExpandHeight)
			{
				IList<RectTransform> itemList = _itemList;
				float num = maxHeight - colHeight;
				float num2 = itemList.Count;
				num3 = num / num2;
				num4 = yOffset;
				goto IL_0057;
			}
			TextAnchor textAnchor = m_ChildAlignment;
			float num5;
			float num6;
			if (2u >= (uint)(textAnchor + -3))
			{
				num5 = (maxHeight - colHeight) * 0.5f;
			}
			else
			{
				if (2u < (uint)(textAnchor + -6))
				{
					num6 = yOffset;
					goto IL_022a;
				}
				num5 = maxHeight - colHeight;
			}
			num6 = num5 + yOffset;
			goto IL_022a;
			IL_022a:
			float num10;
			float num11;
			float num12;
			if (ExpandHorizontalSpacing)
			{
				IList<RectTransform> itemList2 = _itemList;
				int count = itemList2.Count;
				IList<RectTransform> itemList3 = _itemList;
				float num7 = (maxHeight - colHeight) / (float)(count + -1);
				if (itemList3.Count >= 2)
				{
					TextAnchor textAnchor2 = m_ChildAlignment;
					if (2u >= (uint)(textAnchor2 + -3))
					{
						IList<RectTransform> itemList4 = _itemList;
						float num8 = itemList4.Count + -1;
						float num9 = num7 * -0.5f * num8;
						num10 = num6 + num9;
						num11 = 0f;
						num12 = num7;
					}
					else if (2u >= (uint)(textAnchor2 + -6))
					{
						IList<RectTransform> itemList5 = _itemList;
						float num13 = num7 * (float)(itemList5.Count + -1);
						num10 = num6 - num13;
						num11 = 0f;
						num12 = num7;
					}
					else
					{
						num11 = 0f;
						num12 = num7;
						num10 = num6;
					}
				}
				else
				{
					num11 = 0f;
					num12 = num7;
					num10 = num6;
				}
				goto IL_0065;
			}
			num3 = 0f;
			num4 = num6;
			goto IL_0057;
			IL_0065:
			IList<RectTransform> itemList6 = _itemList;
			float num14 = num10;
			int num15 = 0;
			while (itemList6.Count > num15)
			{
				TextAnchor textAnchor3 = m_ChildAlignment;
				int index;
				if (8u >= (uint)textAnchor3)
				{
					if (((1 << (int)textAnchor3) & 0x124) != 0)
					{
						IList<RectTransform> itemList7 = _itemList;
						index = itemList7.Count + ~num15;
					}
					else
					{
						index = num15;
					}
				}
				else
				{
					index = num15;
				}
				IList<RectTransform> itemList8 = _itemList;
				RectTransform rect = itemList8[index];
				float preferredSize = LayoutUtility.GetPreferredSize(rect, 0);
				float num16 = num11 + LayoutUtility.GetPreferredSize(rect, 1);
				TextAnchor textAnchor4 = m_ChildAlignment;
				float num17 = (ChildForceExpandWidth ? colWidth : preferredSize);
				float num18 = ((!(num16 < maxHeight)) ? maxHeight : num16);
				float num20;
				if (8u >= (uint)textAnchor4)
				{
					int num19 = 1 << (int)textAnchor4;
					float num21;
					if ((num19 & 0x92) == 0)
					{
						if ((num19 & 0x124) == 0)
						{
							num20 = xOffset;
							goto IL_0174;
						}
						num21 = colWidth - num17;
					}
					else
					{
						num21 = (colWidth - num17) * 0.5f;
					}
					num20 = num21 + xOffset;
				}
				else
				{
					num20 = xOffset;
				}
				goto IL_0174;
				IL_0174:
				float num22 = num14 + ((!(!ExpandHorizontalSpacing | (num15 == 0))) ? num12 : -0f);
				float pos;
				float size;
				int axis2;
				if (axis != 0)
				{
					pos = num22;
					size = num18;
					axis2 = 1;
				}
				else
				{
					pos = num20;
					size = num17;
					axis2 = 0;
				}
				SetChildAlongAxis(rect, axis2, pos, size);
				IList<RectTransform> itemList9 = _itemList;
				float num24;
				if (itemList9.Count + -1 > num15)
				{
					float num23 = num18 + SpacingY;
					num24 = num22 + num23;
				}
				else
				{
					num24 = num22;
				}
				itemList6 = _itemList;
				num15++;
				num14 = num24;
			}
			return;
			IL_0057:
			num11 = num3;
			num12 = 0f;
			num10 = num4;
			goto IL_0065;
		}

		public float GetGreatestMinimumChildWidth()
		{
			long bits = 0L;
			List<RectTransform> list = rectChildren;
			float num = 0f;
			int num2 = 0;
			while (list.Count > num2)
			{
				_ = list[num2];
				float num3 = LayoutUtility.GetMinWidth(__Rewind.Reference<RectTransform>(bits));
				list = rectChildren;
				num2++;
				num = ((!(num < num3)) ? num : num3);
			}
			return num;
		}

		public float GetGreatestMinimumChildHeigth()
		{
			long bits = 0L;
			List<RectTransform> list = rectChildren;
			float num = 0f;
			int num2 = 0;
			while (list.Count > num2)
			{
				_ = list[num2];
				float num3 = LayoutUtility.GetMinHeight(__Rewind.Reference<RectTransform>(bits));
				list = rectChildren;
				num2++;
				num = ((!(num < num3)) ? num : num3);
			}
			return num;
		}
	}
}
