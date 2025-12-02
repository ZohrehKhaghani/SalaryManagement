using OvertimePolicies.Shared;

namespace SalaryManagementAPI.Contracts.Requests
{
    public class SalaryUpdateRequest
    {
        /// <summary>
        /// شناسه
        /// </summary>
        public int Id { get; set; }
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