using System.Diagnostics;
using System.Net.Mail;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Utilities
{
    public class EMailUtility
    {
        private List<UserInfo> admins { get; set; }

        public EMailUtility(IUserInfoRepository userInfoRepository) 
        {
            //取得管理者郵件
            admins = userInfoRepository.GetByCondition(i => (i.GroupId == 1 || i.GroupId == 2) && i.Account.Contains("@")).ToList();
        }

        /// <summary>
        /// 寄發郵件給管理者
        /// </summary>
        public void SendEmail(TakeLeave takeLeave)
        {
            using var msg = new MailMessage 
            {
                From = new MailAddress("powerbyit@gmail.com", "公司管理系統", System.Text.Encoding.UTF8),
                Subject = $"{takeLeave.UserInfo.EnglishName} 請假審核通知！", //郵件標題
                SubjectEncoding = System.Text.Encoding.UTF8,
                Body = $"{takeLeave.UserInfo.EnglishName} 於 {DateTimeParse(takeLeave.CreateDate)} 申請 {DateTimeParse(takeLeave.TakeLeaveDateS)} 至 {DateTimeParse(takeLeave.TakeLeaveDateE)} " + 
                   $"請假類別為：{takeLeave.TakeLeaveType?.TypeName}，請審核！",  //郵件內容
                BodyEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true //是否是HTML郵件 
            };

            using var client = new SmtpClient("smtp.gmail.com", 587) 
            {
                Credentials = new System.Net.NetworkCredential("powerbyit@gmail.com", "opexnwlstfejrqzq"), //帳號密碼
                EnableSsl = true, //gmail預設開啟驗證
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            //收件者
            admins.ForEach(f => msg.To.Add(f.Account));

            //寄出郵件
            client.Send(msg);
        }

        private string DateTimeParse(DateTime dateTime)
        {
            int years = dateTime.Year - 1911;
            return $"{years}/{dateTime:MM/dd HH:mm}";
        }
    }
}