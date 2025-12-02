using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json;
using System.Xml.Serialization;
using System.Globalization;
using CsvHelper;
using SalaryManagementAPI.Shared;
using System.Text;
using System.Reflection;

namespace SalaryManagementAPI.ModelBinders
{
    public class DynamicFormatModelBinder : IModelBinder
    {
        #region Private Conversion Methods
        private static object XmlDeserializer(string xml, Type targetType)
        {
            var serializer = new XmlSerializer(targetType);

            using var reader = new StringReader(xml);
            return serializer.Deserialize(reader);
        }
        private static object CsvConvert(string csv, Type targetType)
        {
            using var reader = new StringReader(csv);
            using var csvReader = new CsvReader(reader, CultureInfo.InvariantCulture);

            IEnumerable<object> records = csvReader.GetRecords(targetType);
            return records.FirstOrDefault();
        }
        private static object CustomConvert(string content, Type targetType)
        {
            using var reader = new StreamReader(content);
            string customContent = reader.ReadToEnd();
            string[] lines = customContent.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length < 2)
                throw new FormatException("Custome format must have at least 2 lines.");


            string[] headers = lines[0].Split('/');
            string[] values = lines[1].Split('/');

            object convertedObject = Activator.CreateInstance(targetType);
            for (int i = 0; i < headers.Length; i++)
            {
                var prop = targetType.GetProperty(headers[i], BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (prop != null)
                {
                    var convertedValue = Convert.ChangeType(values[i], prop.PropertyType);
                    prop.SetValue(convertedObject, convertedValue);
                }
            }

            return convertedObject;
        }
        #endregion

        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            string payloadFormatString = bindingContext.ActionContext.RouteData.Values["payloadFormat"]?.ToString();
            if (!Enum.TryParse<PayloadFormat>(payloadFormatString, true, out var payloadFormat))
                throw new NotSupportedException($"Unsupported payload format: {payloadFormatString}");

            string body;
            using (var reader = new StreamReader(bindingContext.HttpContext.Request.Body, Encoding.UTF8))
                body = await reader.ReadToEndAsync();

            object model;
            switch (payloadFormat)
            {
                case PayloadFormat.Json:
                    model = JsonSerializer.Deserialize(body, bindingContext.ModelType, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
                    break;
                case PayloadFormat.Xml:
                    model = XmlDeserializer(body, bindingContext.ModelType);
                    break;
                case PayloadFormat.Csv:
                    model = CsvConvert(body, bindingContext.ModelType);
                    break;
                case PayloadFormat.Custom:
                    model = CustomConvert(body, bindingContext.ModelType);
                    break;
                default:
                    bindingContext.Result = ModelBindingResult.Failed();
                    return;
            }

            bindingContext.Result = ModelBindingResult.Success(model);
        }
    }
}
