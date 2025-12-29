using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

[Table("AC_BANKRCPT_DETAIL")]
public class BankReceiptDetail
{
    public int Id { get; set; }

    [JsonPropertyName("THT_ID")]
    [Column("THT_ID")]
    public int HeadId { get; set; }

    [JsonPropertyName("TDT_CH_CODE")]
    [Column("TDT_CH_CODE")]
    public string ChCode { get; set; } = string.Empty;

    [JsonPropertyName("TDT_NARRATION")]
    [Column("TDT_NARRATION")]
    public string? Narration { get; set; }

    [JsonPropertyName("TDT_DR_AMOUNT")]
    [Column("TDT_DR_AMOUNT")]
    public decimal? DrAmount { get; set; }

    [JsonPropertyName("TDT_CR_AMOUNT")]
    [Column("TDT_CR_AMOUNT")]
    public decimal? CrAmount { get; set; }

    [JsonPropertyName("TDT_AM_ID")]
    [Column("TDT_AM_ID")]
    public int? AmId { get; set; }
}
