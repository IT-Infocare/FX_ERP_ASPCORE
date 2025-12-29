using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

[Table("AC_BANKRCPT_HEAD")]
public class BankReceiptHead
{
    [Column("THT_ID")]
    public int Id { get; set; }

    [JsonPropertyName("THT_VCHNO_DISPLAY")]
    [Column("THT_VCHNO_DISPLAY")]
    public string VchNo { get; set; } = string.Empty;

    [JsonPropertyName("THT_DATE")]
    [Column("THT_DATE")]
    public DateTime Date { get; set; }

    [JsonPropertyName("THT_AC_CODE")]
    [Column("THT_AC_CODE")]
    public string AcCode { get; set; } = string.Empty;

    [JsonPropertyName("THT_CHQ_NO")]
    [Column("THT_CHQ_NO")]
    public string? ChqNo { get; set; }

    [JsonPropertyName("THT_CHQ_DATE")]
    [Column("THT_CHQ_DATE")]
    public DateTime? ChqDate { get; set; }

    [JsonPropertyName("THT_DR_AMOUNT")]
    [Column("THT_DR_AMOUNT")]
    public decimal? DrAmount { get; set; }

    [JsonPropertyName("THT_CR_AMOUNT")]
    [Column("THT_CR_AMOUNT")]
    public decimal? CrAmount { get; set; }

    [JsonPropertyName("THT_NARRATION")]
    [Column("THT_NARRATION")]
    public string? Narration { get; set; }

    [JsonPropertyName("THT_DRAWEE_BANK")]
    [Column("THT_DRAWEE_BANK")]
    public string? DraweeBank { get; set; }

    [JsonPropertyName("COMP_CODE")]
    [Column("COMP_CODE")]
    public int? CompCode { get; set; }

    [JsonPropertyName("THT_VH_ID")]
    [Column("THT_VH_ID")]
    public int? PfId { get; set; }

    public string? DocPath { get; set; }

    [JsonPropertyName("IS_DELETED")]
    [Column("IS_DELETED")]
    public bool IsDeleted { get; set; }

    public int? IsConfirmed { get; set; }
}
