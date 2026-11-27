using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace StashInsureAll.UI
{
    public static class IconLoader
    {
        private static Sprite _icon;

        public static Sprite InsureIcon
        {
            get
            {
                if (_icon == null)
                {
                    _icon = LoadEmbeddedPng("StashInsureAll.Assets.insure-icon.png");
                }

                return _icon;
            }
        }

        private static Sprite LoadEmbeddedPng(string resourceName)
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                using Stream stream = assembly.GetManifestResourceStream(resourceName);
                if (stream == null)
                {
                    Plugin.Log?.LogError($"Missing embedded icon resource: {resourceName}. Available: {string.Join(", ", assembly.GetManifestResourceNames())}");
                    return null;
                }

                byte[] bytes = new byte[stream.Length];
                int read = 0;
                while (read < bytes.Length)
                {
                    int n = stream.Read(bytes, read, bytes.Length - read);
                    if (n <= 0)
                    {
                        break;
                    }

                    read += n;
                }

                Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
                if (!ImageConversion.LoadImage(texture, bytes, markNonReadable: true))
                {
                    Plugin.Log?.LogError("Failed to decode insure-icon.png");
                    return null;
                }

                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                return Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
            }
            catch (Exception ex)
            {
                Plugin.Log?.LogError($"IconLoader failed: {ex}");
                return null;
            }
        }
    }
}
