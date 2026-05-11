using System.Collections.Generic;
using UnityEngine;

namespace GeoGame.Localization
{
    /// <summary>
    /// 城市名称本地化工具类
    /// </summary>
    public static class CityNameLocalizer
    {
        // 主要城市的中文翻译映射表
        private static readonly Dictionary<string, string> cityTranslations = new Dictionary<string, string>()
        {
            // 中国
            { "Shanghai", "上海" },
            { "Beijing", "北京" },
            { "Guangzhou", "广州" },
            { "Shenzhen", "深圳" },
            { "Chengdu", "成都" },
            { "Chongqing", "重庆" },
            { "Tianjin", "天津" },
            { "Wuhan", "武汉" },
            { "Nanjing", "南京" },
            { "Xi'an", "西安" },
            { "Hangzhou", "杭州" },
            { "Hong Kong", "香港" },
            { "Macau", "澳门" },
            { "Taipei", "台北" },
            
            // 日本
            { "Tokyo", "东京" },
            { "Osaka", "大阪" },
            { "Kyoto", "京都" },
            { "Yokohama", "横滨" },
            { "Nagoya", "名古屋" },
            { "Sapporo", "札幌" },
            { "Fukuoka", "福冈" },
            { "Kobe", "神户" },
            
            // 韩国
            { "Seoul", "首尔" },
            { "Busan", "釜山" },
            { "Incheon", "仁川" },
            { "Daegu", "大邱" },
            
            // 东南亚
            { "Singapore", "新加坡" },
            { "Bangkok", "曼谷" },
            { "Chiang Mai", "清迈" },
            { "Manila", "马尼拉" },
            { "Jakarta", "雅加达" },
            { "Kuala Lumpur", "吉隆坡" },
            { "Hanoi", "河内" },
            { "Ho Chi Minh City", "胡志明市" },
            { "Yangon", "仰光" },
            { "Rangoon", "仰光" },
            
            // 南亚
            { "Mumbai", "孟买" },
            { "Delhi", "德里" },
            { "Bangalore", "班加罗尔" },
            { "Kolkata", "加尔各答" },
            { "Chennai", "钦奈" },
            { "Dhaka", "达卡" },
            { "Karachi", "卡拉奇" },
            { "Islamabad", "伊斯兰堡" },
            { "Kathmandu", "加德满都" },
            
            // 中东
            { "Dubai", "迪拜" },
            { "Abu Dhabi", "阿布扎比" },
            { "Riyadh", "利雅得" },
            { "Tehran", "德黑兰" },
            { "Baghdad", "巴格达" },
            { "Istanbul", "伊斯坦布尔" },
            { "Ankara", "安卡拉" },
            { "Jerusalem", "耶路撒冷" },
            { "Tel Aviv-Yafo", "特拉维夫" },
            { "Beirut", "贝鲁特" },
            { "Damascus", "大马士革" },
            { "Doha", "多哈" },
            
            // 欧洲
            { "London", "伦敦" },
            { "Paris", "巴黎" },
            { "Berlin", "柏林" },
            { "Madrid", "马德里" },
            { "Rome", "罗马" },
            { "Amsterdam", "阿姆斯特丹" },
            { "Vienna", "维也纳" },
            { "Brussels", "布鲁塞尔" },
            { "Athens", "雅典" },
            { "Moscow", "莫斯科" },
            { "Saint Petersburg", "圣彼得堡" },
            { "Stockholm", "斯德哥尔摩" },
            { "Copenhagen", "哥本哈根" },
            { "Oslo", "奥斯陆" },
            { "Helsinki", "赫尔辛基" },
            { "Warsaw", "华沙" },
            { "Prague", "布拉格" },
            { "Budapest", "布达佩斯" },
            { "Bucharest", "布加勒斯特" },
            { "Lisbon", "里斯本" },
            { "Dublin", "都柏林" },
            { "Zurich", "苏黎世" },
            { "Geneva", "日内瓦" },
            { "Tirana", "地拉那" },
            { "Sarajevo", "萨拉热窝" },
            { "Astana", "阿斯塔纳" },
            { "Almaty", "阿拉木图" },
            
            // 非洲
            { "Cairo", "开罗" },
            { "Lagos", "拉各斯" },
            { "Nairobi", "内罗毕" },
            { "Johannesburg", "约翰内斯堡" },
            { "Cape Town", "开普敦" },
            { "Casablanca", "卡萨布兰卡" },
            { "Addis Ababa", "亚的斯亚贝巴" },
            { "Algiers", "阿尔及尔" },
            { "Tunis", "突尼斯" },
            { "Kinshasa", "金沙萨" },
            { "Praia", "普拉亚" },
            { "Dakar", "达喀尔" },
            { "Abidjan", "阿比让" },
            { "Accra", "阿克拉" },
            
            // 北美
            { "New York", "纽约" },
            { "Los Angeles", "洛杉矶" },
            { "Chicago", "芝加哥" },
            { "Houston", "休斯顿" },
            { "San Francisco", "旧金山" },
            { "Washington", "华盛顿" },
            { "Boston", "波士顿" },
            { "Seattle", "西雅图" },
            { "Miami", "迈阿密" },
            { "Toronto", "多伦多" },
            { "Montreal", "蒙特利尔" },
            { "Vancouver", "温哥华" },
            { "Mexico City", "墨西哥城" },
            
            // 南美
            { "São Paulo", "圣保罗" },
            { "Rio de Janeiro", "里约热内卢" },
            { "Buenos Aires", "布宜诺斯艾利斯" },
            { "Lima", "利马" },
            { "Bogotá", "波哥大" },
            { "Santiago", "圣地亚哥" },
            { "Caracas", "加拉加斯" },
            
            // 大洋洲
            { "Sydney", "悉尼" },
            { "Melbourne", "墨尔本" },
            { "Brisbane", "布里斯班" },
            { "Perth", "珀斯" },
            { "Auckland", "奥克兰" },
            { "Wellington", "惠灵顿" },
        };

        /// <summary>
        /// 获取城市的本地化名称
        /// </summary>
        public static string GetLocalizedCityName(string englishName)
        {
            // 如果当前不是中文语言，直接返回英文名
            if (LocalizationManager.Instance == null || 
                LocalizationManager.Instance.ActiveLanguage == null || 
                LocalizationManager.Instance.ActiveLanguage.languageDisplayName != "简体中文")
            {
                return englishName;
            }

            // 查找中文翻译
            if (cityTranslations.TryGetValue(englishName, out string chineseName))
            {
                return chineseName;
            }

            // 如果没有翻译，返回原名
            return englishName;
        }

        /// <summary>
        /// 获取本地化的城市对象名称
        /// </summary>
        public static string GetLocalizedCityName(City city)
        {
            if (city == null) return "";
            return GetLocalizedCityName(city.name);
        }
    }
}
