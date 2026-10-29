using UnityEngine;

public static class SplitRule
{
    public static string CreateSplitChunkName(string baseName, long i)
    {
        return $"{baseName}.{i:D5}";
    }
}