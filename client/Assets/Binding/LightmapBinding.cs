// Runtime data for one scene: the APK lightmap atlases plus one entry per
// lightmapped renderer. Built by the editor tool from tools/lightmaps/manifest.json;
// referenced from the scene by a LightmapBinder component so the textures end up
// in the player build.

using System;
using UnityEngine;

namespace BSRecovery.Runtime
{
    [CreateAssetMenu(menuName = "BS Recovery/Lightmap Binding")]
    public sealed class LightmapBinding : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            // stable hierarchy path: "Root/Child/Leaf", with "[n]" when siblings
            // share a name; no GlobalObjectId, no instance ids
            public string path;
            public string rendererType;
            public int lightmapIndex;
            // Recovered static-batch meshes already store atlas-space UV2, so
            // their renderer scale/offset must be identity. Keep the APK ST in
            // scaleOffset for provenance and use this flag when applying it.
            public bool atlasUvEncoded;
            public Vector4 scaleOffset;
        }

        public string scenePath;
        public int lightmapsMode;
        public Texture2D[] atlases = new Texture2D[0];
        public Entry[] entries = new Entry[0];
    }
}
