using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Common.Csv
{
    public sealed partial class CsvBuilder
    {
        // The BOM is what makes Excel read the file as UTF-8, so Arabic text displays correctly.
        private static readonly UTF8Encoding Utf8WithBom = new(encoderShouldEmitUTF8Identifier: true);
        private static readonly char[] SpecialCharacters = [',', '"', '\r', '\n'];

        private readonly StringBuilder _builder = new();
        private readonly int _columnCount;

        public CsvBuilder(params string[] headers)
        {
            _columnCount = headers.Length;
            AppendLine(headers.Select(Escape));   // headers are constants, so they are not sanitized
        }

        public CsvBuilder AddRow(params object?[] cells)
        {
            if (cells.Length != _columnCount)
                throw new ArgumentException($"Expected {_columnCount} cells but got {cells.Length}.", nameof(cells));

            AppendLine(cells.Select(cell => Escape(Format(cell))));
            return this;
        }

        public byte[] ToBytes() => [.. Utf8WithBom.GetPreamble(), .. Utf8WithBom.GetBytes(_builder.ToString())];

        private void AppendLine(IEnumerable<string> cells) =>
            _builder.Append(string.Join(',', cells)).Append("\r\n");

        // Dates reach this builder already converted to Jordan time by the caller.
        private static string Format(object? value) => value switch
        {
            null => string.Empty,
            string text => Sanitize(text),
            DateTime dateTime => dateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            bool flag => flag ? "Yes" : "No",
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),   // numbers and enums
            _ => Sanitize(value.ToString() ?? string.Empty)
        };

        // CSV/formula injection: a cell that starts with = + - @ is run as a formula by Excel.
        // Plain numbers and phone numbers (+962791234567) are digits only, so they are left alone.
        private static string Sanitize(string value)
        {
            if (value.Length == 0) return value;

            var startsLikeFormula = value[0] is '=' or '+' or '-' or '@' or '\t' or '\r';
            return startsLikeFormula && !PlainNumber().IsMatch(value) ? "'" + value : value;
        }

        private static string Escape(string value) =>
            value.IndexOfAny(SpecialCharacters) >= 0
                ? $"\"{value.Replace("\"", "\"\"")}\""
                : value;

        [GeneratedRegex("^[+-]?[0-9]+$")]
        private static partial Regex PlainNumber();
    }
}