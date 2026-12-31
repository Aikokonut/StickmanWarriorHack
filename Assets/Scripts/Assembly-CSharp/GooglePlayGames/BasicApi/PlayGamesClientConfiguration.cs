using System.Collections.Generic;
using System.Linq;

namespace GooglePlayGames.BasicApi
{
	public struct PlayGamesClientConfiguration
	{
		public class Builder
		{
			private bool mEnableSaveGames;

			private List<string> mScopes;

			private bool mHidePopups;

			private bool mRequestAuthCode;

			private bool mForceRefresh;

			private bool mRequestEmail;

			private bool mRequestIdToken;

			private string mAccountName;

			public Builder EnableSavedGames()
			{
				mEnableSaveGames = true;
				return this;
			}

			public Builder EnableHidePopups()
			{
				mHidePopups = true;
				return this;
			}

			public Builder RequestServerAuthCode(bool forceRefresh)
			{
				mForceRefresh = forceRefresh;
				mRequestAuthCode = true;
				return this;
			}

			public Builder RequestEmail()
			{
				mRequestEmail = true;
				return this;
			}

			public Builder RequestIdToken()
			{
				mRequestIdToken = true;
				return this;
			}

			public Builder SetAccountName(string accountName)
			{
				mAccountName = accountName;
				return this;
			}

			public Builder AddOauthScope(string scope)
			{
				List<string> list = mScopes;
				List<string> list3;
				if (list == null)
				{
					List<string> list2 = new List<string>();
					mScopes = list2;
					list3 = mScopes;
				}
				else
				{
					list3 = list;
				}
				list3.Add(scope);
				return this;
			}

			public PlayGamesClientConfiguration Build()
			{
				return new PlayGamesClientConfiguration(this);
			}

			internal bool HasEnableSaveGames()
			{
				return mEnableSaveGames;
			}

			internal bool IsRequestingAuthCode()
			{
				return mRequestAuthCode;
			}

			internal bool IsHidingPopups()
			{
				return mHidePopups;
			}

			internal bool IsForcingRefresh()
			{
				return mForceRefresh;
			}

			internal bool IsRequestingEmail()
			{
				return mRequestEmail;
			}

			internal bool IsRequestingIdToken()
			{
				return mRequestIdToken;
			}

			internal string GetAccountName()
			{
				return mAccountName;
			}

			internal string[] getScopes()
			{
				List<string> list = mScopes;
				if (list != null)
				{
					return list.ToArray();
				}
				return new string[0];
			}
		}

		public static readonly PlayGamesClientConfiguration DefaultConfiguration;

		private readonly bool mEnableSavedGames;

		private readonly string[] mScopes;

		private readonly bool mRequestAuthCode;

		private readonly bool mForceRefresh;

		private readonly bool mHidePopups;

		private readonly bool mRequestEmail;

		private readonly bool mRequestIdToken;

		private readonly string mAccountName;

		public bool EnableSavedGames => mEnableSavedGames;

		public bool IsHidingPopups => mHidePopups;

		public bool IsRequestingAuthCode => mRequestAuthCode;

		public bool IsForcingRefresh => mForceRefresh;

		public bool IsRequestingEmail => mRequestEmail;

		public bool IsRequestingIdToken => mRequestIdToken;

		public string AccountName => mAccountName;

		public string[] Scopes => mScopes;

		private PlayGamesClientConfiguration(Builder builder)
		{
			mEnableSavedGames = builder.HasEnableSaveGames();
			mScopes = builder.getScopes();
			mHidePopups = builder.IsHidingPopups();
			mRequestAuthCode = builder.IsRequestingAuthCode();
			mForceRefresh = builder.IsForcingRefresh();
			mRequestEmail = builder.IsRequestingEmail();
			mRequestIdToken = builder.IsRequestingIdToken();
			mAccountName = builder.GetAccountName();
		}

		public static bool operator ==(PlayGamesClientConfiguration c1, PlayGamesClientConfiguration c2)
		{
			byte b = ((!(c1.mEnableSavedGames ^ c2.mEnableSavedGames) && !(c1.mForceRefresh ^ c2.mForceRefresh) && !(c1.mHidePopups ^ c2.mHidePopups) && !(c1.mRequestEmail ^ c2.mRequestEmail) && !(c1.mRequestAuthCode ^ c2.mRequestAuthCode) && c1.mScopes.SequenceEqual(c2.mScopes) && !(c1.mAccountName != c2.mAccountName)) ? ((byte)1) : ((byte)0));
			return (byte)(b & 1) != 0;
		}

		public static bool operator !=(PlayGamesClientConfiguration c1, PlayGamesClientConfiguration c2)
		{
			return (byte)(~((c1 == c2) ? 1u : 0u) & 1) != 0;
		}

		public override int GetHashCode()
		{
			__Rewind.Note("3 part(s) of this method were not recovered: virtual slot 2 not found on string[]; VTable value used as data (%1274 Load); VTable value used as data (%1278 Load)");
			bool flag = mEnableSavedGames;
			int hashCode = flag.GetHashCode();
			flag = mForceRefresh;
			int hashCode2 = flag.GetHashCode();
			flag = mHidePopups;
			int hashCode3 = flag.GetHashCode();
			flag = mRequestEmail;
			int hashCode4 = flag.GetHashCode();
			flag = mRequestAuthCode;
			int hashCode5 = flag.GetHashCode();
			string[] array = mScopes;
			long num = __Rewind.Opaque<long>("__call_indirect(__vtable(), t6, __vtable(), 0L, 0L)");
			string text = mAccountName;
			int num2 = hashCode2 - hashCode + (hashCode << 5);
			int num3 = hashCode3 - num2 + (num2 << 5);
			int num4 = hashCode4 - num3 + (num3 << 5);
			int num5 = hashCode5 - num4 + (num4 << 5);
			int num6 = (int)num - num5 + (num5 << 5);
			return text.GetHashCode() - num6 + (num6 << 5) + -436995377;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is PlayGamesClientConfiguration))
			{
				return false;
			}
			return this == (PlayGamesClientConfiguration)obj;
		}

		static PlayGamesClientConfiguration()
		{
			Builder builder = new Builder();
			PlayGamesClientConfiguration defaultConfiguration = new PlayGamesClientConfiguration(builder);
			DefaultConfiguration = defaultConfiguration;
		}
	}
}
