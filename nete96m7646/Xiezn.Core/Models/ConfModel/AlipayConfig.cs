using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Xiezn.Core.Models.ConfModel
{
    public class AlipayConfig
    {
		// 应用ID,您的APPID
		public static string AppId = "9021000127605975";

		// 支付宝网关
		public static string Gatewayurl = "https://openapi-sandbox.dl.alipaydev.com/gateway.do";

		// 商户私钥，您的原始格式RSA私钥
        public static string PrivateKey = "MIIEogIBAAKCAQEArhqtoAKM5NVJIZ/F2o57CMR1pKrKN3Db8khuZGVk0vVYaQ68sLTKs1x2NeN0KjpOCjK36keGasK4ZbKGBnrKaem70Miq1mZjIu0EZiV2IAnLQ8rWfPXJGlrykcjBVyJoFgcmQcURSkB52E/WjEjX7QnsE4TesTnep0ZHKEdLcwRvx2Qe5iBrVrcMeHAzjDjTDu6i0WQ+ArHE8cD+kIlp1lTZdiorLsHD3LKVR9q6cYQhDzbfemc0tLjMa0f+mid7HPkU8totpB5c4JAO52XhlU9dItJovmMbYtxb/+8Mrdx13vXXEKfJqeYBIQwAarBps2dRLQ8D/O1QqmnbvhlPXQIDAQABAoIBAGP9sG/wZwjZsfmcsF44bFL5ufMLn729lKSOktAYJ5K9E7yqmRYHj075sG58pm/GMqHKxTPJRlq0YIEPyceY5/1yHsrnJK6j+RXK+DbOFwyJc3MI4Ky94HTBfQTbPqcTfKICEye8zZROeWwRVlAVWeWqSCphqiAw8z4wr5djcuKn2LewE9IVN2VU8zCMhQi7/V7DHuFJm8eZUNPDl8A88osPDJTFLx2+YE2FLOttrz/WN70TG1AtyVEtq/FoNzRalyBCtFLUN0Sy9DauI3CbeIj9L4tF8pqTQY7/TifoQxowHmUO0LuO/QOdc7ANJuz8cHXjvpzW7SDr/Y/G/2ZHX6ECgYEA+cGdWl1NyHOGdi95a/gY8cj04dwudW2+Mn2QhNQP5IQTHlnC6Mcg+ZzN3leYmS94v8M3Mi0he7upE+xONrc4Ky/sG+oGa45ASME1OdOEaVVo5U9NneD81MloJKvHp+6Sq2Kxyd4SkPM2DsyHgVu+JNJ5iZhmgcoZcB0B2Pm1YpkCgYEAsnToJVMsM464XGh06lpMY1NfAmtJbrZ5pXMlWEfwyugvHGgxjk2AFpw4TS90DgbXZkDN+eCjidiJc8tAwbM3mgPnm8F0sYt7ypZuq96O1MDKLVxcVNeo+E5fpcF2yy5OkYPlSA/IIGTxuK8z1MowHlNjnkPCD9cDlEvIM91vUWUCgYAU1ZTlw+DINvLhiwZK/nA+QzBCYxaxDw2NsrHKktIckvPxVTWQK4RRrkXyJUaCiNY+0O8azW78nmP1WIIRyGj0GVRN49DTShOMvilNgJqMGubcMihcYjdVHNQGMxo9pQYxK9N+7nqIAvHgfClVniyXb8NZug/bBdvnYVQVIIeECQKBgALzpBNZ+NUxeyMsJyLpM3JBIsUreR93rTNrYCbBqd3xUTYrEwbDiWbWVqgQLN8+hbmPQNjtOkdBaaScrAmIKVdG0UHmRUPahsWnD1WQbNRgC/gMGwrcNlNFGJfpR0m9Dleh0t0KRckjYkwnube/UGRwBKnNfRw99jUxu7H/66NxAoGACHRC8fY6nkFPeC6n/Noeqbv4796KoB7JwfFx4MtjButiWOtoRYIdhNFhVdzsxwABWDr0+ye/KjNDzbTOBpcqekA2xXuhoP9Y/vpKEn+i5tMWp97PoGmR8JdjqWrn0uyr7j3BXg1LN0Kpo1m7ZKBJVFvRbNuURxpshh/s2sfByXY=";
		// 支付宝公钥,查看地址：https://openhome.alipay.com/platform/keyManage.htm 对应APPID下的支付宝公钥。
        public static string AlipayPublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA2ANDY9KTvI3dJdCw/p5MZIyPf6nCY2BixoYLSXrejy+7UOl1eJC8U4XHG1gnqo4cFwyYu9J5Uk3898eTqvwLxq0CUn1N1dT5LhvpJFwTqyxnDzbewYDTdpAytC9iyNR1KgoIB5nnHjnf2xl+IDIMiOb949UOsr7cHkKNYkY29CoxK1ItKAeKHY27U49lssFRjO8RUk22pLstMDFZ+p7kUAHcJO4tsl7lmj1OP7u/cgKIg/T91mTnVzWThRgTmZsKv07PmbFziUEA9lUb5FCuE/8k1a5G8PmlxkLfjdJaNQiJxaYy9VU/FEZBv9u8+57mBjhXuq8fy829H+PkE+AKyQIDAQAB";

		// 签名方式
		public static string SignType = "RSA2";

		// 编码格式
		public static string CharSet = "UTF-8";
	}
}
