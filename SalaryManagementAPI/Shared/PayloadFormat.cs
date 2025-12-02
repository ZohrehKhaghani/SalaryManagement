namespace SalaryManagementAPI.Shared
{
    /// <summary>
    /// نوع ورودی ارسالی از سمت کلاینت
    /// </summary>
    public enum PayloadFormat : byte
    {
        Json = 1,
        Xml = 2,
        Csv = 3,
        Custom = 4
    }
}