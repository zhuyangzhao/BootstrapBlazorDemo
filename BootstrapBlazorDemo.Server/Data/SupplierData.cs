using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Data;

public static class SupplierData
{
    public static List<Supplier> GetDemoData()
    {
        return new List<Supplier>
        {
            new() { Id = 1, Code = "S001", Name = "联想(北京)有限公司", Contact = "张经理", Phone = "13900139001", Email = "zhang@lenovo.com", Address = "北京市海淀区联想总部", Category = "IT设备", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 2, Code = "S002", Name = "戴尔(中国)有限公司", Contact = "李经理", Phone = "13900139002", Email = "li@dell.com", Address = "上海市长宁区来福士广场", Category = "IT设备", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 3, Code = "S003", Name = "惠普(中国)有限公司", Contact = "王经理", Phone = "13900139003", Email = "wang@hp.com", Address = "北京市朝阳区惠普大厦", Category = "IT设备", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 4, Code = "S004", Name = "华硕电脑(上海)", Contact = "刘经理", Phone = "13900139004", Email = "liu@asus.com", Address = "上海市闵行区华硕总部", Category = "IT设备", CreditLevel = "AA", Status = "正常" },
            new() { Id = 5, Code = "S005", Name = "罗技电子(苏州)", Contact = "陈经理", Phone = "13900139005", Email = "chen@logitech.com", Address = "苏州市工业园区罗技", Category = "外设产品", CreditLevel = "AA", Status = "正常" },
            new() { Id = 6, Code = "S006", Name = "三星电子(中国)", Contact = "周经理", Phone = "13900139006", Email = "zhou@samsung.com", Address = "北京市朝阳区三星大厦", Category = "IT设备", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 7, Code = "S007", Name = "英特尔(中国)", Contact = "吴经理", Phone = "13900139007", Email = "wu@intel.com", Address = "北京市海淀区英特尔", Category = "芯片", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 8, Code = "S008", Name = "AMD中国", Contact = "郑经理", Phone = "13900139008", Email = "zheng@amd.com", Address = "上海市张江高科AMD", Category = "芯片", CreditLevel = "AA", Status = "正常" },
            new() { Id = 9, Code = "S009", Name = "英伟达中国", Contact = "孙经理", Phone = "13900139009", Email = "sun@nvidia.com", Address = "北京市海淀区英伟达", Category = "芯片", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 10, Code = "S010", Name = "西部数据(上海)", Contact = "黄经理", Phone = "13900139010", Email = "huang@wd.com", Address = "上海市浦东新区西部数据", Category = "存储设备", CreditLevel = "AA", Status = "正常" },
            new() { Id = 11, Code = "S011", Name = "希捷科技(苏州)", Contact = "林经理", Phone = "13900139011", Email = "lin@seagate.com", Address = "苏州市工业园区希捷", Category = "存储设备", CreditLevel = "AA", Status = "正常" },
            new() { Id = 12, Code = "S012", Name = "金士顿科技(上海)", Contact = "许经理", Phone = "13900139012", Email = "xu@kingston.com", Address = "上海市静安区金士顿", Category = "存储设备", CreditLevel = "AA", Status = "正常" },
            new() { Id = 13, Code = "S013", Name = "东芝(中国)", Contact = "何经理", Phone = "13900139013", Email = "he@toshiba.com", Address = "北京市朝阳区东芝大厦", Category = "IT设备", CreditLevel = "AA", Status = "正常" },
            new() { Id = 14, Code = "S014", Name = "松下电器(中国)", Contact = "罗经理", Phone = "13900139014", Email = "luo@panasonic.com", Address = "北京市朝阳区松下电器", Category = "电器", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 15, Code = "S015", Name = "索尼(中国)", Contact = "宋经理", Phone = "13900139015", Email = "song@sony.com", Address = "北京市朝阳区索尼大厦", Category = "电子产品", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 16, Code = "S016", Name = "飞利浦(中国)", Contact = "唐经理", Phone = "13900139016", Email = "tang@philips.com", Address = "上海市静安区飞利浦", Category = "电器", CreditLevel = "AA", Status = "正常" },
            new() { Id = 17, Code = "S017", Name = "爱普生(中国)", Contact = "韩经理", Phone = "13900139017", Email = "han@epson.com", Address = "北京市朝阳区爱普生", Category = "办公设备", CreditLevel = "AA", Status = "正常" },
            new() { Id = 18, Code = "S018", Name = "佳能(中国)", Contact = "崔经理", Phone = "13900139018", Email = "cui@canon.com", Address = "北京市朝阳区佳能大厦", Category = "办公设备", CreditLevel = "AAA", Status = "正常" },
            new() { Id = 19, Code = "S019", Name = "富士施乐(中国)", Contact = "曹经理", Phone = "13900139019", Email = "cao@xerox.com", Address = "上海市浦东新区富士施乐", Category = "办公设备", CreditLevel = "AA", Status = "正常" },
            new() { Id = 20, Code = "S020", Name = "理光(中国)", Contact = "白经理", Phone = "13900139020", Email = "bai@ricoh.com", Address = "北京市朝阳区理光大厦", Category = "办公设备", CreditLevel = "AA", Status = "正常" },
            new() { Id = 21, Code = "S021", Name = "得力集团", Contact = "蒋经理", Phone = "13900139021", Email = "jiang@deli.com", Address = "浙江省宁波市得力总部", Category = "办公用品", CreditLevel = "AA", Status = "正常" },
            new() { Id = 22, Code = "S022", Name = "齐心集团", Contact = "潘经理", Phone = "13900139022", Email = "pan@comix.com", Address = "广东省深圳市齐心大厦", Category = "办公用品", CreditLevel = "A", Status = "正常" },
            new() { Id = 23, Code = "S023", Name = "晨光文具", Contact = "冯经理", Phone = "13900139023", Email = "feng@mg-pen.com", Address = "上海市闵行区晨光总部", Category = "办公用品", CreditLevel = "AA", Status = "正常" },
            new() { Id = 24, Code = "S024", Name = "公牛集团", Contact = "丁经理", Phone = "13900139024", Email = "ding@gongniu.com", Address = "浙江省慈溪市公牛总部", Category = "电器配件", CreditLevel = "AA", Status = "正常" },
            new() { Id = 25, Code = "S025", Name = "绿联科技", Contact = "彭经理", Phone = "13900139025", Email = "peng@ugreen.com", Address = "广东省深圳市绿联大厦", Category = "配件产品", CreditLevel = "A", Status = "正常" }
        };
    }
}
