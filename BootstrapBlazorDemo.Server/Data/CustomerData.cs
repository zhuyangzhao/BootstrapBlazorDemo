using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Data;

public static class CustomerData
{
    public static List<Customer> GetDemoData()
    {
        return new List<Customer>
        {
            new() { Id = 1, Code = "C001", Name = "华为技术有限公司", Contact = "张经理", Phone = "13800138001", Email = "zhang@huawei.com", Address = "深圳市龙岗区坂田华为总部", Category = "科技企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 2, Code = "C002", Name = "阿里巴巴集团", Contact = "李总", Phone = "13800138002", Email = "li@alibaba.com", Address = "杭州市余杭区淘宝城", Category = "互联网企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 3, Code = "C003", Name = "腾讯科技有限公司", Contact = "王总监", Phone = "13800138003", Email = "wang@tencent.com", Address = "深圳市南山区腾讯大厦", Category = "互联网企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 4, Code = "C004", Name = "京东集团", Contact = "刘经理", Phone = "13800138004", Email = "liu@jd.com", Address = "北京市亦庄经济开发区", Category = "电商平台", CreditLevel = "AA", Status = "正常" },
            new() { Id = 5, Code = "C005", Name = "百度在线网络技术", Contact = "陈主管", Phone = "13800138005", Email = "chen@baidu.com", Address = "北京市海淀区百度科技园", Category = "互联网企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 6, Code = "C006", Name = "小米科技有限责任公司", Contact = "周经理", Phone = "13800138006", Email = "zhou@xiaomi.com", Address = "北京市海淀区小米科技园", Category = "科技企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 7, Code = "C007", Name = "美团网络技术", Contact = "吴经理", Phone = "13800138007", Email = "wu@meituan.com", Address = "北京市朝阳区望京SOHO", Category = "互联网企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 8, Code = "C008", Name = "字节跳动科技", Contact = "郑经理", Phone = "13800138008", Email = "zheng@bytedance.com", Address = "北京市海淀区知春路", Category = "互联网企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 9, Code = "C009", Name = "网易公司", Contact = "孙总", Phone = "13800138009", Email = "sun@163.com", Address = "杭州市滨江区网易大厦", Category = "互联网企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 10, Code = "C010", Name = "拼多多", Contact = "黄经理", Phone = "13800138010", Email = "huang@pinduoduo.com", Address = "上海市长宁区拼多多总部", Category = "电商平台", CreditLevel = "AA", Status = "正常" },
            new() { Id = 11, Code = "C011", Name = "滴滴出行科技", Contact = "林经理", Phone = "13800138011", Email = "lin@didi.com", Address = "北京市海淀区滴滴大厦", Category = "互联网企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 12, Code = "C012", Name = "快手科技", Contact = "许经理", Phone = "13800138012", Email = "xu@kuaishou.com", Address = "北京市海淀区快手总部", Category = "互联网企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 13, Code = "C013", Name = "哔哩哔哩", Contact = "何经理", Phone = "13800138013", Email = "he@bilibili.com", Address = "上海市杨浦区哔哩哔哩总部", Category = "互联网企业", CreditLevel = "A", Status = "正常" },
            new() { Id = 14, Code = "C014", Name = "顺丰速运", Contact = "罗经理", Phone = "13800138014", Email = "luo@sf-express.com", Address = "深圳市福田区顺丰大厦", Category = "物流企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 15, Code = "C015", Name = "中国移动通信", Contact = "宋经理", Phone = "13800138015", Email = "song@chinamobile.com", Address = "北京市西城区移动大厦", Category = "通信企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 16, Code = "C016", Name = "中国电信集团", Contact = "唐经理", Phone = "13800138016", Email = "tang@chinatelecom.com", Address = "北京市西城区电信大厦", Category = "通信企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 17, Code = "C017", Name = "中国联通", Contact = "韩经理", Phone = "13800138017", Email = "han@chinaunicom.com", Address = "北京市西城区联通大厦", Category = "通信企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 18, Code = "C018", Name = "海尔集团", Contact = "崔经理", Phone = "13800138018", Email = "cui@haier.com", Address = "青岛市海尔工业园", Category = "制造企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 19, Code = "C019", Name = "格力电器", Contact = "曹经理", Phone = "13800138019", Email = "cao@gree.com", Address = "珠海市格力电器总部", Category = "制造企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 20, Code = "C020", Name = "比亚迪汽车工业", Contact = "白经理", Phone = "13800138020", Email = "bai@byd.com", Address = "深圳市坪山区比亚迪总部", Category = "制造企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 21, Code = "C021", Name = "宁德时代新能源", Contact = "蒋经理", Phone = "13800138021", Email = "jiang@catl.com", Address = "宁德市蕉城区宁德时代", Category = "科技企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 22, Code = "C022", Name = "大疆创新科技", Contact = "潘经理", Phone = "13800138022", Email = "pan@dj.com", Address = "深圳市南山区大疆总部", Category = "科技企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 23, Code = "C023", Name = "三一重工", Contact = "冯经理", Phone = "13800138023", Email = "feng@sany.com", Address = "长沙市经开区三一重工", Category = "制造企业", CreditLevel = "AA", Status = "正常" },
            new() { Id = 24, Code = "C024", Name = "中车集团", Contact = "丁经理", Phone = "13800138024", Email = "ding@crrc.com", Address = "北京市丰台区中车大厦", Category = "制造企业", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 25, Code = "C025", Name = "国家电网", Contact = "彭经理", Phone = "13800138025", Email = "peng@sgcc.com", Address = "北京市西城区国家电网", Category = "能源企业", CreditLevel = "AAA", Status = "正常" }
        };
    }
}
