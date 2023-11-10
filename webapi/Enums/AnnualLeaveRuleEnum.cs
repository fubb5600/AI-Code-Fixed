using System.ComponentModel;

namespace webapi.Enums;

public enum AnnualLeaveRuleEnum
{
    [Description("未滿6個月")]
    LessSixMonths = 1,
    [Description("6個月至未滿1年")]
    LessOneYear = 2,
    [Description("滿第1年")]
    OneYear = 3,
    [Description("滿第2年")]
    TwoYear = 4,
    [Description("滿第3年")]
    ThreeYear = 5,
    [Description("滿第4年")]
    FourYear = 6,
    [Description("滿第5年")]
    FiveYear = 7,
    [Description("滿第6年")]
    SixYear = 8,
    [Description("滿第7年")]
    SevenYear = 9,
    [Description("滿第8年")]
    EightYear = 10,
    [Description("滿第9年")]
    NineYear = 11,
    [Description("滿第10年")]
    TenYear = 12,
    [Description("滿第11年")]
    ElevenYear = 13,
    [Description("滿第12年")]
    TwelveYear = 14,
    [Description("滿第13年")]
    ThirteenYear = 15,
    [Description("滿第14年")]
    FourteenYear = 16,
    [Description("滿第15年")]
    FifteenYear = 17,
    [Description("滿第16年")]
    SixteenYear = 18,
    [Description("滿第17年")]
    SeventeenYear = 19,
    [Description("滿第18年")]
    EighteenYear = 20,
    [Description("滿第19年")]
    NineteenYear = 21,
    [Description("滿第20年")]
    TwentyYear = 22,
    [Description("滿第21年")]
    TwentyOneYear = 23,
    [Description("滿第22年")]
    TwentyTwoYear = 24,
    [Description("滿第23年")]
    TwentyThreeYear = 25,
    [Description("滿第24年")]
    TwentyFourYear = 26,
    [Description("滿第25年")]
    TwentyFiveYear = 27
}
