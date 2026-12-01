namespace TEngine
{
    /// <summary>
    /// 缓存文件清理方式
    /// <remarks>成员名与 YooAsset 的 ClearCacheMethods 清理方式字符串一一对应</remarks>
    /// </summary>
    public enum EFileClearMode
    {
        /// <summary>
        /// 清理所有资源包文件
        /// </summary>
        ClearAllBundleFiles,

        /// <summary>
        /// 清理未在使用的资源包文件
        /// </summary>
        ClearUnusedBundleFiles,

        /// <summary>
        /// 清理指定地址的资源包文件
        /// </summary>
        ClearBundleFilesByLocations,

        /// <summary>
        /// 清理指定标签的资源包文件
        /// </summary>
        ClearBundleFilesByTags,

        /// <summary>
        /// 清理所有清单文件
        /// </summary>
        ClearAllManifestFiles,

        /// <summary>
        /// 清理未在使用的清单文件
        /// </summary>
        ClearUnusedManifestFiles,
    }
}
