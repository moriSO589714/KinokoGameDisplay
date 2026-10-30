using UnityEngine;

public static class SplitRule
{
    public static string CreateSplitChunkName(string baseName, long i)
    {
        if(i == 0)
        {
            //ここを変えてしまうと過去のディスプレイで追加されたゲームが動かなくなってしまうのであくまで応急処置
            return $"{baseName}.{i:D3}";
        }
        return $"{baseName}.{i:D5}";
    }
}