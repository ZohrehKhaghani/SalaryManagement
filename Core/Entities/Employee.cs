namespace Core.Entities
{
    /// <summary>
    /// کارمند
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// شناسه
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// نام
        /// </summary>
        public string FirstName { get; set; }
        /// <summary>
        /// نام خانوادگی
        /// </summary>
        public string LastName { get; set; }
        /// <summary>
        /// لیست جزییات حقوق
        /// </summary>
        public List<Compensation> Compensations { get; set; }
    }
}
