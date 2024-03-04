using webapi.Models;

namespace webapi.ViewModels;

public class CompanyBenefitsStatisticsViewModel
{
    public string MonthYear { get; set; } = string.Empty;
    public int Income { get; set; }
    public int Expense { get; set; }
    public int Balance { get; set; }
    public List<CompanyBenefits>  CompanyBenefits { get; set; } = new List<CompanyBenefits>();
}
