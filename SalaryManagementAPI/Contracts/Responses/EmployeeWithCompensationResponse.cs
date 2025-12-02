namespace SalaryManagementAPI.Contracts.Responses
{
    public class EmployeeWithCompensationResponse
    {
        /// <summary>
        /// شناسه کارمند
        /// </summary>
        public int EmployeeId { get; set; }
        /// <summary>
        /// نام و نام خانوادگی
        /// </summary>
        public string FullName { get; set; }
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
        /// حقوق محاسبه شده
        /// </summary>
        public decimal CalculatedSalary { get; set; }
    }
}