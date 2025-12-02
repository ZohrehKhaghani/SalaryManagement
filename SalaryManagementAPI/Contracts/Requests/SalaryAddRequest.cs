using OvertimePolicies.Shared;

namespace SalaryManagementAPI.Contracts.Requests
{
    public class SalaryAddRequest
    {
        /// <summary>
        /// نام
        /// </summary>
        public string FirstName { get; set; }
        /// <summary>
        /// نام خانوادگی
        /// </summary>
        public string LastName { get; set; }
        /// <summary>
        /// حقوق پایه
        /// </summary>
        public decimal BasePay { get; set; }
        /// <summary>
        /// حق جذب
        /// </summary>
        public decimal SignOnBonus { get; set; }
        /// <summary>
        /// حق ایاب و ذهاب
        /// </summary>
        public decimal TransportationAllowance { get; set; }
        /// <summary>
        /// تاریخ
        /// </summary>
        public DateTime Date { get; set; }
        /// <summary>
        /// نوع اضافه کار
        /// </summary>
        public OvertimeType OvertimeType { get; set; }
        /// <summary>
        /// ساعات اضافه کار
        /// </summary>
        public int OvertimeHours { get; set; }
    }
}