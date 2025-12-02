namespace OvertimePolicies.Shared
{
    /// <summary>
    /// نوع اضافه کار
    /// </summary>
    public enum OvertimeType : byte
    {
        /// <summary>
        /// عادی
        /// </summary>
        Regular = 1,
        /// <summary>
        /// ایام تعطیل
        /// </summary>
        Holiday = 2,
        /// <summary>
        /// شیفت شب
        /// </summary>
        NightShift = 3
    }
}
