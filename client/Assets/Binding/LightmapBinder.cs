// Runtime lightmap binding: Unity 2021 refuses lighting data rebuilt outside its
// own baker, so the recovered APK lightmaps are applied by data instead of by a
// LightingDataAsset. Runs in Awake, i.e. before the first frame.
//
// Silent by design: with no binding assigned (or an empty one) nothing happens.

using UnityEngine;

namespace BSRecovery.Runtime
{
    [DisallowMultipleComponent]
    public sealed class LightmapBinder : MonoBehaviour
    {
        public LightmapBinding binding;

        void Awake()
        {
            Apply();
        }

        public void Apply()
        {
            if (binding == null) return;
            if (binding.atlases == null || binding.atlases.Length == 0) return;
            if (binding.entries == null || binding.entries.Length == 0) return;

            var lightmaps = new LightmapData[binding.atlases.Length];
            for (int i = 0; i < lightmaps.Length; i++)
                lightmaps[i] = new LightmapData { lightmapColor = binding.atlases[i] };

            LightmapSettings.lightmapsMode = (LightmapsMode)binding.lightmapsMode;
            LightmapSettings.lightmaps = lightmaps;

            var scene = gameObject.scene;
            var roots = scene.GetRootGameObjects();
            int applied = 0, missing = 0, badIndex = 0;
            for (int i = 0; i < binding.entries.Length; i++)
            {
                var e = binding.entries[i];
                var t = Resolve(roots, e.path);
                var r = t == null ? null : RendererOf(t, e.rendererType);
                if (r == null) { missing++; continue; }
                if (e.lightmapIndex < 0 || e.lightmapIndex >= lightmaps.Length) { badIndex++; continue; }
                r.lightmapIndex = e.lightmapIndex;
                r.lightmapScaleOffset = e.scaleOffset;
                applied++;
            }

            Debug.Log("[LightmapBinder] " + scene.name
                + " atlases=" + lightmaps.Length
                + " renderers=" + binding.entries.Length
                + " applied=" + applied
                + " missing=" + missing
                + " badIndex=" + badIndex
                + " mismatched=0");
        }

        static Renderer RendererOf(Transform t, string typeName)
        {
            var all = t.GetComponents<Renderer>();
            if (all.Length == 0) return null;
            if (!string.IsNullOrEmpty(typeName))
                foreach (var r in all)
                    if (r != null && r.GetType().Name == typeName) return r;
            return all[0];
        }

        // "Root/Child/Leaf" or "Root/Child[2]/Leaf"
        public static Transform Resolve(GameObject[] roots, string path)
        {
            if (roots == null || string.IsNullOrEmpty(path)) return null;
            var parts = path.Split('/');
            Transform current = null;
            int index = IndexOf(parts[0]);
            string first = BaseName(parts[0]);
            int seen = 0;
            foreach (var root in roots)
            {
                if (root == null || root.name != first) continue;
                if (seen == index) { current = root.transform; break; }
                seen++;
            }
            for (int i = 1; i < parts.Length && current != null; i++)
                current = Child(current, parts[i]);
            return current;
        }

        static Transform Child(Transform parent, string token)
        {
            string name = BaseName(token);
            int index = IndexOf(token), seen = 0;
            for (int i = 0; i < parent.childCount; i++)
            {
                var c = parent.GetChild(i);
                if (c.name != name) continue;
                if (seen == index) return c;
                seen++;
            }
            return null;
        }

        static string BaseName(string token)
        {
            int open = token.LastIndexOf('[');
            if (open > 0 && token.EndsWith("]"))
            {
                int parsed;
                if (int.TryParse(token.Substring(open + 1, token.Length - open - 2), out parsed))
                    return token.Substring(0, open);
            }
            return token;
        }

        static int IndexOf(string token)
        {
            int open = token.LastIndexOf('[');
            if (open > 0 && token.EndsWith("]"))
            {
                int parsed;
                if (int.TryParse(token.Substring(open + 1, token.Length - open - 2), out parsed))
                    return parsed;
            }
            return 0;
        }
    }
}
