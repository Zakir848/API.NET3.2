using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using System.Text;
using Web3_Afternoon.Dtos;

namespace Web3_Afternoon.Formatters
{
    public class CarVCardInputFormatter : TextInputFormatter
    {
        public CarVCardInputFormatter()
        {
            SupportedMediaTypes.Add(
                MediaTypeHeaderValue.Parse("text/vcard")
            );

            SupportedEncodings.Add(Encoding.UTF8);
            SupportedEncodings.Add(Encoding.Unicode);
        }

        protected override bool CanReadType(Type type)
        {
            if (type == typeof(CarAddDto))
                return true;

            return false;
        }

        public override async Task<InputFormatterResult> ReadRequestBodyAsync(
            InputFormatterContext context,
            Encoding encoding)
        {
            var request = context.HttpContext.Request;

            using var reader = new StreamReader(request.Body, encoding);

            try
            {
                await ReadLineAsync("BEGIN:VCARD", context, reader);

                await ReadLineAsync("VERSION:3.0", context, reader);

                var mv = await ReadLineAsync("MV:", context, reader);

                var split = mv.Substring(3).Trim().Split("-");

                var car = new CarAddDto
                {
                    Model = split[0],
                    Vendor = split[1]
                };

                var yearLine =
                    await ReadLineAsync("NOTE:Year", context, reader);

                car.Year = int.Parse(
                    yearLine.Split("=")[1].Trim()
                );

                var engineLine =
                    await ReadLineAsync("NOTE:Engine", context, reader);

                car.Engine = double.Parse(
                    engineLine.Split("=")[1].Trim()
                );

                await ReadLineAsync("END:VCARD", context, reader);

                return await InputFormatterResult.SuccessAsync(car);
            }
            catch
            {
                return await InputFormatterResult.FailureAsync();
            }
        }

        private static async Task<string> ReadLineAsync(
            string expectedText,
            InputFormatterContext context,
            StreamReader reader)
        {
            var line = await reader.ReadLineAsync();

            if (line is null || !line.StartsWith(expectedText))
            {
                var errorMessage =
                    $"Looked for '{expectedText}' and got '{line}'";

                context.ModelState.TryAddModelError(
                    context.ModelName,
                    errorMessage
                );

                throw new Exception(errorMessage);
            }

            return line;
        }
    }
}