using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace StarMapExpanded
{
	public static class CustomImages
	{
		public static void LoadImages()
		{
			CustomImages.AddImages("sun_yellow", "space/sun_yellow.png");
			CustomImages.AddImages("worm_white_hole", "space/worm_white_hole.png");
			CustomImages.AddImages("worm_black_hole", "space/worm_black_hole.png");

		}

		private static void AddImages(string id, string filePath)
		{
			try
			{
				string text = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), filePath);
				global::Debug.Log("[StarMapExpanded] Full path for icon '" + id + "': " + text);
				if (!File.Exists(text))
				{
					global::Debug.LogWarning("[StarMapExpanded] Icon file not found: " + text);
				}
				else
				{
					Texture2D texture2D = new Texture2D(2, 2);
					texture2D.LoadImage(File.ReadAllBytes(text));
					texture2D.filterMode = FilterMode.Bilinear;
					Sprite value = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), Vector2.zero);
					Assets.Sprites.Add(new HashedString(id), value);
				}
			}
			catch (Exception ex)
			{
				global::Debug.LogError("[StarMapExpanded] Failed to load icon '" + id + "': " + ex.Message);
			}
		}
	}
}
