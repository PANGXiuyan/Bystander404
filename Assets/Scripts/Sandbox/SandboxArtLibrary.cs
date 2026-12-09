using System.Collections.Generic;
using UnityEngine;

namespace Bystander404.Sandbox
{
    /// <summary>Loads the twelve supplied PNGs and uses their visible bounds without altering the source art.</summary>
    public class SandboxArtLibrary : MonoBehaviour
    {
        public static readonly string[] ItemFiles = { "cracked phone", "chat bubble", "cracked unread dot",
            "blank paper avatar", "camera", "microphone", "crumpled photo", "empty chair",
            "band-aid", "umbrella", "paper crane", "folded sticky note" };
        private readonly List<Sprite> sprites = new List<Sprite>();

        public Sprite LoadItem(int index)
        {
            string itemName = ItemFiles[index];
            Texture2D texture = Resources.Load<Texture2D>("SandboxArt/" + itemName);
            if (texture == null)
            {
                Debug.LogError("Sandbox art missing: " + itemName);
                return null;
            }
            // Discard transparent padding for display only. Keep a small edge margin.
            Color32[] pixels = texture.GetPixels32();
            int left = texture.width, bottom = texture.height, right = -1, top = -1;
            for (int y = 0; y < texture.height; y++)
                for (int x = 0; x < texture.width; x++)
                    if (pixels[y * texture.width + x].a > 8)
                    {
                        left = Mathf.Min(left, x); right = Mathf.Max(right, x);
                        bottom = Mathf.Min(bottom, y); top = Mathf.Max(top, y);
                    }
            if (right < left)
            {
                Debug.LogError("Sandbox art is fully transparent: " + itemName);
                return null;
            }
            left = Mathf.Max(0, left - 2); bottom = Mathf.Max(0, bottom - 2);
            right = Mathf.Min(texture.width - 1, right + 2);
            top = Mathf.Min(texture.height - 1, top + 2);
            Sprite sprite = Sprite.Create(texture, new Rect(left, bottom, right - left + 1, top - bottom + 1),
                new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
            sprite.name = itemName;
            sprites.Add(sprite);
            return sprite;
        }

        private void OnDestroy()
        {
            foreach (Sprite sprite in sprites) if (sprite != null) Destroy(sprite);
        }
    }
}
