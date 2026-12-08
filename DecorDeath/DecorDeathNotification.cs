using System.Collections.Generic;
using System.IO;
using System.Reflection;
using STRINGS;
using UnityEngine;
using UnityEngine.UI;

namespace DecorDeath
{

	internal static class DecorDeathNotification
	{
		public static bool IsAvailable
		{
			get
			{
				return DecorDeathNotification.isAvailable;
			}
		}

		public static Notification CreateNotification()
		{
			return new Notification("DECOR DEATH", NotificationType.Custom, (List<Notification> _, object _) => DecorDeathNotification.BuildTooltip(), null, false, 0f, null, null, null, true, false, false)
			{
				customNotificationID = "DecorDeathNotification",
				playSound = false
			};
		}

		public static void RegisterPrefab(NotificationScreen screen)
		{
			if (screen.customNotificationPrefabs.Exists((NotificationScreen.CustomNotificationPrefabs prefab) => prefab.ID == "DecorDeathNotification"))
			{
				DecorDeathNotification.isAvailable = true;
				return;
			}
			NotificationScreen.CustomNotificationPrefabs customNotificationPrefabs = screen.customNotificationPrefabs.Find((NotificationScreen.CustomNotificationPrefabs prefab) => prefab.ID == "LargeImpactNotification");
			if (((customNotificationPrefabs != null) ? customNotificationPrefabs.notificationPrefab : null) == null || customNotificationPrefabs.parentFolder == null)
			{
				DecorDeathNotification.isAvailable = false;
				return;
			}
			GameObject gameObject = Object.Instantiate<GameObject>(customNotificationPrefabs.notificationPrefab, customNotificationPrefabs.notificationPrefab.transform.parent);
			gameObject.name = "DecorDeathNotificationPrefab";
			gameObject.SetActive(false);
			DecorDeathNotification.TryApplyArtwork(gameObject);
			DecorDeathNotification.ReplaceController(gameObject);
			screen.customNotificationPrefabs.Add(new NotificationScreen.CustomNotificationPrefabs
			{
				ID = "DecorDeathNotification",
				notificationPrefab = gameObject,
				parentFolder = customNotificationPrefabs.parentFolder
			});
			DecorDeathNotification.isAvailable = true;
		}

		private static void ReplaceController(GameObject prefab)
		{
			LargeImpactorNotificationUI component = prefab.GetComponent<LargeImpactorNotificationUI>();
			if (component == null)
			{
				DecorDeathNotification.isAvailable = false;
				return;
			}
			prefab.AddComponent<DecorDeathNotificationUI>().CopyFrom(component);
			UnityEngine.Object.DestroyImmediate(component);
		}

		private static string BuildTooltip()
		{
			float seconds;
			if (!DecorDeathTimer.TryGetRemainingTime(out seconds))
			{
				return "Meus duplicantes logo sucumbirão aos efeitos da decoração precária.";
			}
			return "Meus duplicantes vão tolerar uma decoração feia... por enquanto.\n\n" + DUPLICANTS.MODIFIERS.TIME_REMAINING.Replace("{0}", GameUtil.GetFormattedCycles(seconds, "F1", false));
		}

		public static bool TryGetVisibleRemainingTime(out float remainingTime)
		{
			if (DecorDeathTimer.TryGetRemainingTime(out remainingTime))
			{
				return true;
			}
			remainingTime = 0f;
			if (GameClock.Instance == null || !DecorDeathCustomSettings.ShouldShowGracePeriodNotificationPreview())
			{
				return false;
			}
			remainingTime = Mathf.Min(30f, 80f - DecorDeathTimer.ElapsedSeconds);
			return remainingTime > 0f;
		}

		public static float GetVisibleDurationSeconds()
		{
			if (!DecorDeathCustomSettings.HasGracePeriod())
			{
				return 30f;
			}
			return DecorDeathTimer.TotalDurationSeconds;
		}

		private static void TryApplyArtwork(GameObject prefab)
		{
			Sprite sprite = DecorDeathNotification.LoadBannerReplacementSprite();
			if (sprite == null)
			{
				return;
			}
			Image image = DecorDeathNotification.FindArtworkImage(prefab);
			if (image != null)
			{
				image.sprite = sprite;
			}
		}

		private static Image FindArtworkImage(GameObject prefab)
		{
			foreach (Image image in prefab.GetComponentsInChildren<Image>(true))
			{
				if (DecorDeathNotification.ShouldReplaceSprite(image.sprite))
				{
					return image;
				}
			}
			return null;
		}

		private static bool ShouldReplaceSprite(Sprite sprite)
		{
			return ((sprite != null) ? sprite.name : null) == "LargeImpactNotificationBannerPlaceholder";
		}

		private static Sprite LoadBannerReplacementSprite()
		{
			if (DecorDeathNotification.bannerReplacementSprite != null)
			{
				return DecorDeathNotification.bannerReplacementSprite;
			}
			string path = Path.Combine(DecorDeathNotification.GetAssetRoot(), "banner.png");
			if (!File.Exists(path))
			{
				return null;
			}
			byte[] data = File.ReadAllBytes(path);
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			texture2D.name = "DecorDeathNotificationBanner";
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.filterMode = FilterMode.Bilinear;
			if (!texture2D.LoadImage(data, false))
			{
				return null;
			}
			DecorDeathNotification.bannerReplacementSprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), new Vector2(0.5f, 0.5f), 100f);
			DecorDeathNotification.bannerReplacementSprite.name = "DecorDeathNotificationBanner";
			return DecorDeathNotification.bannerReplacementSprite;
		}
		private static string GetAssetRoot()
		{
			return Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".", "assets");
		}

		public const string NotificationId = "DecorDeathNotification";

		public const string BannerPlaceholderSpriteName = "LargeImpactNotificationBannerPlaceholder";

		public const string BannerAssetFileName = "banner.png";

		private const string NotificationTitle = "DECOR DEATH";

		private const string AssetsFolderName = "assets";

		private const float PreviewDurationSeconds = 30f;

		private const float ColonyStartOffsetSeconds = 50f;

		private const string SourceNotificationId = "LargeImpactNotification";

		private static bool isAvailable;

		private static Sprite bannerReplacementSprite;
	}
}
