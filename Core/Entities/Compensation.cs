namespace Core.Entities
{
    /// <summary>
    /// حقوق و مزایا
    /// </summary>
    public class Compensation
    {
        /// <summary>
        /// شناسه
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// شناسه کارمند
        /// </summary>
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        /// <summary>
        /// حقوق پایه ماهانه
        /// </summary>
        public decimal BasePay { get; set; }
        /// <summary>
        /// حق جذب
        /// </summary>
        public decimal SignOnBonus { get; set; }
        /// <summary>
        /// ایاب و ذهاب ماهانه
        /// </summary>
        public decimal TransportationAllowance { get; set; }
        /// <summary>
        //  ساعات اضافه کار
        /// </summary>
        public int OvertimeHours { get; set; }
        /// <summary>
        /// تاریخ پرداخت/محاسبه حقوق
        /// </summary>
        public DateTime Date { get; set; }
        /// <summary>
        /// حقوق پرداختی
        /// </summary>
        public decimal CalculatedSalary { get; set; }
    }
}
