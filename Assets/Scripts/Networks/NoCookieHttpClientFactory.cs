using Google.Apis.Http;
using System.Net;
using System.Net.Http;

/// <summary>
/// デフォルトのHttpClientFactoryにより生成されるCookieContainerが取得するWin32に含まれるFIXED_INFO構造体にShift-JISでエンコードされたものが存在した場合、MonoがUTF-8として読むことによるバグが発生するため、CookieContainerを利用しないClientFactoryを作成する
/// (※PC名とかが日本語になっていた場合トークン生成が上手く行かないバグの回避用)
/// </summary>
public class NoCookieHttpClientFactory : HttpClientFactory
{
    protected override HttpMessageHandler CreateHandler(CreateHttpClientArgs args)
    {
        var handler = new HttpClientHandler() { UseCookies = false };

        //以下はオーバーライド元のHttpClientFactory(GoogleApis)に記述されているデータ圧縮関係の処理
        //HttpCliengHandlerが自動解凍に対応しているか確認
        if (handler.SupportsAutomaticDecompression)
        {
            //データ圧縮のフラグが立っているか
            if (args.GZipEnabled)
            {
                //ここでの|はビット演算のorを表す。列挙型DecompressionMethodsのビット割り当てを組み合わせることで、複数の設定を同時に指定している
                handler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            }
            else
            {
                handler.AutomaticDecompression = DecompressionMethods.None;
            }
        }

        return handler;
    }
}
