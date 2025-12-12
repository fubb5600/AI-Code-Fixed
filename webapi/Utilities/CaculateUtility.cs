using AutoMapper;
using LinqKit;
using webapi.Enums;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;


namespace webapi.Utilities;

public class CaculateUtility
{
    private readonly IAnnualLeaveRuleRepository _annualLeaveRuleRepository;
    private readonly IAnnualLeaveRepository _annualLeaveRepository;
    private readonly ITakeLeaveRepository _takeLeaveReponsitory;
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly IMapper _mapper;

    public CaculateUtility(IAnnualLeaveRuleRepository annualLeaveRuleRepository, IAnnualLeaveRepository annualLeaveRepository, ITakeLeaveRepository takeLeaveReponsitory, IUserInfoRepository userInfoRepository, IMapper mapper)
    {
        _annualLeaveRuleRepository = annualLeaveRuleRepository;
        _annualLeaveRepository = annualLeaveRepository;
        _takeLeaveReponsitory = takeLeaveReponsitory;
        _userInfoRepository = userInfoRepository;
        _mapper = mapper;
    }


    /// <summary>
    /// 計算 請假時數
    /// </summary>
    public double CaculateTakeLeaveHours(string sDateS, string shour, string smin, string sDateE, string ehour, string emin, string sLunch, string eLunch, string sWork, string eWork)
    {
        string strDateStart = sDateS; //使用者填入的日期
        string strDateEnd = sDateE; //使用者填入的日期
        string strTimeStart = shour + ":" + smin + ":00"; //使用者選擇的時間
        string strTimeEnd = ehour + ":" + emin + ":00"; //使用者選擇的時間

        //上下班時間設定、午休時間設定
        //TimeSpan 上班時間 = new TimeSpan(DateTime.Parse(sDateS + " 09:00:00").Ticks);
        //TimeSpan 下班時間 = new TimeSpan(DateTime.Parse(sDateS + " 18:00:00").Ticks);
        //TimeSpan 午休開始 = new TimeSpan(DateTime.Parse(sDateS + " 12:30:00").Ticks);
        //TimeSpan 午休結束 = new TimeSpan(DateTime.Parse(sDateS + " 13:30:00").Ticks);
        TimeSpan 上班時間 = new TimeSpan(DateTime.Parse(sDateS + " " + sWork).Ticks);
        TimeSpan 下班時間 = new TimeSpan(DateTime.Parse(sDateS + " " + eWork).Ticks);
        TimeSpan 午休開始 = new TimeSpan(DateTime.Parse(sDateS + " " + sLunch).Ticks);
        TimeSpan 午休結束 = new TimeSpan(DateTime.Parse(sDateS + " " + eLunch).Ticks);


        TimeSpan t1 = new TimeSpan(DateTime.Parse(strDateStart + " " + strTimeStart).Ticks);
        TimeSpan t2 = new TimeSpan(DateTime.Parse(strDateEnd + " " + strTimeEnd).Ticks);
        double ts = t2.Subtract(t1).TotalHours;
        if (ts < 0) return 0; //起迄時間錯誤不計算

        TimeSpan date1 = new TimeSpan(DateTime.Parse(strDateStart).Ticks);
        TimeSpan date2 = new TimeSpan(DateTime.Parse(strDateEnd).Ticks);
        double dates = date2.Subtract(date1).TotalDays; //跨越天數

        double 請假時數 = 0;

        for (int i = 0; i <= dates; i++)
        {
            TimeSpan 請假開始 = new TimeSpan(DateTime.Parse(sDateS + " " + strTimeStart).Ticks);
            Boolean 上午開始 = 午休開始.Subtract(請假開始).TotalHours >= 0 ? true : false;
            Boolean 下午開始 = 午休結束.Subtract(請假開始).TotalHours <= 0 ? true : false;
            TimeSpan 請假結束 = new TimeSpan(DateTime.Parse(sDateS + " " + strTimeEnd).Ticks);
            Boolean 上午結束 = 午休開始.Subtract(請假結束).TotalHours >= 0 ? true : false;
            Boolean 下午結束 = 午休結束.Subtract(請假結束).TotalHours <= 0 ? true : false;

            if (i == 0 && i == dates) //同一天
            {
                //請上午,請下午
                if (上午開始 && 上午結束 || 下午開始 && 下午結束)
                {
                    請假時數 += 請假結束.Subtract(請假開始).TotalHours;
                }
                else //請整天,跨越午休
                {
                    if (上午開始) 請假時數 += 午休開始.Subtract(請假開始).TotalHours;
                    if (下午結束) 請假時數 += 請假結束.Subtract(午休結束).TotalHours;
                }
            }
            else if (i == 0 && i < dates) //第一天
            {
                if (上午開始) 請假時數 += 午休開始.Subtract(請假開始).TotalHours + 4.5;
                if (下午開始) 請假時數 += 下班時間.Subtract(請假開始).TotalHours;
            }
            else if (i != 0 && i == dates) //最後一天
            {
                if (上午結束) 請假時數 += 請假結束.Subtract(上班時間).TotalHours;
                else 請假時數 += 3.5;

                if (下午結束) 請假時數 += 請假結束.Subtract(午休結束).TotalHours;
            }
            else
            {
                請假時數 += 8;
            }
        }

        return 請假時數;
    }

    /// <summary>
    /// 計算 員工年資
    /// </summary>
    public string CaculateSeniority(DateTime onBoardDate)
    {
        string seniority = string.Empty;
        DateTime today = DateTime.Now;
        int years = 0;
        int months = 0;
        int days = 0;

        // 計算年
        years = today.Year - onBoardDate.Year;

        // 檢查是否滿一年
        if (today < onBoardDate.AddYears(years) && years != 0)
        {
            years = years - 1;
        }

        // 計算月
        onBoardDate = onBoardDate.AddYears(years);
        if (onBoardDate.Year == today.Year)
        {
            months = today.Month - onBoardDate.Month;
        }
        else
        {
            months = 12 - onBoardDate.Month + today.Month;
        }

        // 檢查是否為完整一個月
        if (today < onBoardDate.AddMonths(months) && months != 0)
        {
            months = months - 1;
        }

        // 計算天
        onBoardDate = onBoardDate.AddMonths(months);
        days = (today - onBoardDate).Days;

        seniority = $"{years:D2}年{months:D2}月{days:D2}日";

        return seniority;
    }

    /// <summary>
    /// 計算 員工年資推算特休假
    /// </summary>
    public void CalculateAnnualTakeLeave(int userInfoId, DateTime onBoardDate)
    {
        DateTime firstDayOfYear = new DateTime(DateTime.Today.Year, 1, 1);
        DateTime lastDayOfYear = new DateTime(DateTime.Today.Year, 12, 31);
        DateTime today = DateTime.Now;
        int years = 0;
        int months = 0;
        int seniority = -1;

        // 計算年
        years = today.Year - onBoardDate.Year;

        // 檢查是否滿一年
        if (today < onBoardDate.AddYears(years) && years != 0)
        {
            years = years - 1;
        }

        if (years <= 0)
        {
            // 計算是否滿6個月
            onBoardDate = onBoardDate.AddYears(years);
            if (onBoardDate.Year == today.Year)
            {
                months = today.Month - onBoardDate.Month;
            }
            else
            {
                months = 12 - onBoardDate.Month + today.Month;
            }

            // 檢查是否為完整一個月
            if (today < onBoardDate.AddMonths(months) && months != 0)
            {
                months = months - 1;
            }
            
            if (months >= 6)
            {
                seniority = 0;
            }
        }
        else
        {
            seniority = years;
        }


        if (seniority > -1 )
        {
            AnnualLeaveRule? annualRule = _annualLeaveRuleRepository.GetByCondition(i => i.AnnualLeaveYears == seniority).FirstOrDefault();
            if (annualRule != null)
            {
                bool IsAdd = true;

                //判斷當年度是否已經有特休假
                List<AnnualLeave> annual = _annualLeaveRepository.GetByCondition(i => i.UserInfoId == userInfoId && i.Status == true && i.SettlementDateS.Date >= firstDayOfYear.Date && i.SettlementDateE.Date <= lastDayOfYear.Date).ToList();
                if (annual.Count > 0)
                {
                    if (annualRule.AnnualLeaveDays <= annual.Sum(s => s.AnnualLeaveDays))
                    {
                        IsAdd = false;
                    }
                    else 
                    {
                        //舊特休假變更Status
                        annual.Select(s => { s.Status = false; return s; }).ToList();
                        _annualLeaveRepository.Update(annual);
                    }
                }

                if (IsAdd)
                {
                    //新增特休假
                    AnnualLeave annualLeave = new AnnualLeave();
                    annualLeave.SettlementDateS = firstDayOfYear;
                    annualLeave.SettlementDateE = lastDayOfYear;
                    annualLeave.AnnualLeaveDays = annualRule.AnnualLeaveDays;
                    annualLeave.AnnualLeaveHours = annualRule.AnnualLeaveHours;
                    annualLeave.UserInfoId = userInfoId;
                    annualLeave.AnnualLeaveRuleId = annualRule.Id;
                    annualLeave.CreateDate = today;
                    annualLeave.Status = true;
                    annualLeave.Memo = annualRule.Description;
                    _annualLeaveRepository.Add(annualLeave);
                }
            }
        }
    }
}
