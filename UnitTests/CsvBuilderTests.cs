using System.Text;

namespace UnitTests;

public class CsvBuilderTests
{
    private static string Text(CsvBuilder csv)
    {
        var bytes = csv.ToBytes();
        return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);   // skip the 3-byte BOM
    }

    [Fact]
    public void The_file_starts_with_a_utf8_bom_so_excel_reads_arabic()
    {
        var bytes = new CsvBuilder("Name").AddRow("محمد").ToBytes();

        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes[..3]);
        Assert.Contains("محمد", Encoding.UTF8.GetString(bytes));
    }

    [Fact]
    public void Commas_and_quotes_are_escaped() =>
        Assert.Equal("Note\r\n\"He said \"\"hi\"\", ok\"\r\n",
            Text(new CsvBuilder("Note").AddRow("He said \"hi\", ok")));

    [Fact]
    public void Line_breaks_inside_a_cell_are_quoted() =>
        Assert.Equal("Note\r\n\"line1\nline2\"\r\n",
            Text(new CsvBuilder("Note").AddRow("line1\nline2")));

    [Theory]
    [InlineData("=1+1", "'=1+1")]
    [InlineData("@SUM(A1)", "'@SUM(A1)")]
    [InlineData("-2+3", "'-2+3")]
    [InlineData("+962791234567", "+962791234567")]   // a phone number is not a formula
    [InlineData("-5", "-5")]                          // neither is a plain number
    [InlineData("normal text", "normal text")]
    public void Cells_that_would_run_as_formulas_are_neutralised(string input, string expected) =>
        Assert.Equal($"Value\r\n{expected}\r\n", Text(new CsvBuilder("Value").AddRow(input)));

    [Fact]
    public void Values_are_formatted_the_same_way_on_every_machine()
    {
        var csv = new CsvBuilder("a", "b", "c", "d", "e", "f", "g", "h")
            .AddRow(null, true, false, new DateTime(2026, 6, 2, 0, 30, 0), new DateOnly(2026, 6, 2),
                1234567, 1.5m, ApplicationStatus.Approved);

        Assert.Equal("a,b,c,d,e,f,g,h\r\n,Yes,No,2026-06-02 00:30,2026-06-02,1234567,1.5,Approved\r\n", Text(csv));
    }

    [Fact]
    public void A_row_with_the_wrong_number_of_cells_is_a_programming_error() =>
        Assert.Throws<ArgumentException>(() => new CsvBuilder("A", "B").AddRow("only one"));
}