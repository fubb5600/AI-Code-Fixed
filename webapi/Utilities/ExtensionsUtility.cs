using System.ComponentModel;
using System.Reflection;
using webapi.Enums;

namespace webapi.Utilities;

public static class ExtensionsUtility
{
    public static string GetEnumDescription(this Enum value)
    {
        FieldInfo? field = value.GetType().GetField(value.ToString());

        DescriptionAttribute[]? attributes = field!.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

        if (attributes != null && attributes.Any())
        {
            return attributes.First().Description;
        }

        return value.ToString();
    }


    public static int GetAnnualLeaveDays(this AnnualLeaveRuleEnum value)
    {
        switch (value)
        {
            case AnnualLeaveRuleEnum.LessSixMonths:
                return 0;
            case AnnualLeaveRuleEnum.LessOneYear:
                return 3;
            case AnnualLeaveRuleEnum.OneYear:
                return 7;
            case AnnualLeaveRuleEnum.TwoYear:
                return 10;
            case AnnualLeaveRuleEnum.ThreeYear:
                return 14;
            case AnnualLeaveRuleEnum.FourYear:
                return 14;
            case AnnualLeaveRuleEnum.FiveYear:
                return 15;
            case AnnualLeaveRuleEnum.SixYear:
                return 15;
            case AnnualLeaveRuleEnum.SevenYear:
                return 15;
            case AnnualLeaveRuleEnum.EightYear:
                return 15;
            case AnnualLeaveRuleEnum.NineYear:
                return 15;
            case AnnualLeaveRuleEnum.TenYear:
                return 16;
            case AnnualLeaveRuleEnum.ElevenYear:
                return 17;
            case AnnualLeaveRuleEnum.TwelveYear:
                return 18;
            case AnnualLeaveRuleEnum.ThirteenYear:
                return 19;
            case AnnualLeaveRuleEnum.FourteenYear:
                return 20;
            case AnnualLeaveRuleEnum.FifteenYear:
                return 21;
            case AnnualLeaveRuleEnum.SixteenYear:
                return 22;
            case AnnualLeaveRuleEnum.SeventeenYear:
                return 23;
            case AnnualLeaveRuleEnum.EighteenYear:
                return 24;
            case AnnualLeaveRuleEnum.NineteenYear:
                return 25;
            case AnnualLeaveRuleEnum.TwentyYear:
                return 26;
            case AnnualLeaveRuleEnum.TwentyOneYear:
                return 27;
            case AnnualLeaveRuleEnum.TwentyTwoYear:
                return 28;
            case AnnualLeaveRuleEnum.TwentyThreeYear:
                return 29;
            case AnnualLeaveRuleEnum.TwentyFourYear:
                return 30;
            case AnnualLeaveRuleEnum.TwentyFiveYear:
                return 30;
            default:
                return 0;
        }
    }

    public static int GetAnnualLeaveHours(this AnnualLeaveRuleEnum value)
    {
        switch (value)
        {
            case AnnualLeaveRuleEnum.LessSixMonths:
                return 0;
            case AnnualLeaveRuleEnum.LessOneYear:
                return 24;
            case AnnualLeaveRuleEnum.OneYear:
                return 56;
            case AnnualLeaveRuleEnum.TwoYear:
                return 80;
            case AnnualLeaveRuleEnum.ThreeYear:
                return 112;
            case AnnualLeaveRuleEnum.FourYear:
                return 112;
            case AnnualLeaveRuleEnum.FiveYear:
                return 120;
            case AnnualLeaveRuleEnum.SixYear:
                return 120;
            case AnnualLeaveRuleEnum.SevenYear:
                return 120;
            case AnnualLeaveRuleEnum.EightYear:
                return 120;
            case AnnualLeaveRuleEnum.NineYear:
                return 120;
            case AnnualLeaveRuleEnum.TenYear:
                return 128;
            case AnnualLeaveRuleEnum.ElevenYear:
                return 136;
            case AnnualLeaveRuleEnum.TwelveYear:
                return 144;
            case AnnualLeaveRuleEnum.ThirteenYear:
                return 152;
            case AnnualLeaveRuleEnum.FourteenYear:
                return 160;
            case AnnualLeaveRuleEnum.FifteenYear:
                return 168;
            case AnnualLeaveRuleEnum.SixteenYear:
                return 176;
            case AnnualLeaveRuleEnum.SeventeenYear:
                return 184;
            case AnnualLeaveRuleEnum.EighteenYear:
                return 192;
            case AnnualLeaveRuleEnum.NineteenYear:
                return 200;
            case AnnualLeaveRuleEnum.TwentyYear:
                return 208;
            case AnnualLeaveRuleEnum.TwentyOneYear:
                return 216;
            case AnnualLeaveRuleEnum.TwentyTwoYear:
                return 224;
            case AnnualLeaveRuleEnum.TwentyThreeYear:
                return 232;
            case AnnualLeaveRuleEnum.TwentyFourYear:
                return 240;
            case AnnualLeaveRuleEnum.TwentyFiveYear:
                return 240;
            default:
                return 0;
        }
    }

    public static int GetAnnualLeaveYears(this AnnualLeaveRuleEnum value)
    {
        switch (value)
        {
            case AnnualLeaveRuleEnum.LessSixMonths:
                return -1;
            case AnnualLeaveRuleEnum.LessOneYear:
                return 0;
            case AnnualLeaveRuleEnum.OneYear:
                return 1;
            case AnnualLeaveRuleEnum.TwoYear:
                return 2;
            case AnnualLeaveRuleEnum.ThreeYear:
                return 3;
            case AnnualLeaveRuleEnum.FourYear:
                return 4;
            case AnnualLeaveRuleEnum.FiveYear:
                return 5;
            case AnnualLeaveRuleEnum.SixYear:
                return 6;
            case AnnualLeaveRuleEnum.SevenYear:
                return 7;
            case AnnualLeaveRuleEnum.EightYear:
                return 8;
            case AnnualLeaveRuleEnum.NineYear:
                return 9;
            case AnnualLeaveRuleEnum.TenYear:
                return 10;
            case AnnualLeaveRuleEnum.ElevenYear:
                return 11;
            case AnnualLeaveRuleEnum.TwelveYear:
                return 12;
            case AnnualLeaveRuleEnum.ThirteenYear:
                return 13;
            case AnnualLeaveRuleEnum.FourteenYear:
                return 14;
            case AnnualLeaveRuleEnum.FifteenYear:
                return 15;
            case AnnualLeaveRuleEnum.SixteenYear:
                return 16;
            case AnnualLeaveRuleEnum.SeventeenYear:
                return 17;
            case AnnualLeaveRuleEnum.EighteenYear:
                return 18;
            case AnnualLeaveRuleEnum.NineteenYear:
                return 19;
            case AnnualLeaveRuleEnum.TwentyYear:
                return 20;
            case AnnualLeaveRuleEnum.TwentyOneYear:
                return 21;
            case AnnualLeaveRuleEnum.TwentyTwoYear:
                return 22;
            case AnnualLeaveRuleEnum.TwentyThreeYear:
                return 23;
            case AnnualLeaveRuleEnum.TwentyFourYear:
                return 24;
            case AnnualLeaveRuleEnum.TwentyFiveYear:
                return 25;
            default:
                return 0;
        }
    }
}

