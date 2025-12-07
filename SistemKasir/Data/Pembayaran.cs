namespace SistemKasir.Data;

public class Pembayaran
{
    public int pembayaran_id { get; set; }
    public int pesanan_id { get; set; }
    public DateTime tanggal_bayar { get; set; }
    public bool metode_pembayaran{get;set;}
    public decimal total { get; set; }
    public decimal uang_bayar { get; set; }
    public decimal kembalian { get; set; }
}