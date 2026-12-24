using System.Collections.Generic;

namespace DragonBallDemo
{
    public static class SpineCache
    {
        static readonly Dictionary<string, SpineSkeletonData> Cache = new();

        // đọc dữ liệu spine một lần rồi dùng lại
        public static SpineSkeletonData Get(SpineAsset asset)
        {
            if (Cache.TryGetValue(asset.Id, out SpineSkeletonData data)) return data;
            data = new SpineSkeletonData(asset.Json.text, new SpineAtlas(asset.Atlas.text));
            Cache[asset.Id] = data;
            return data;
        }
    }
}
