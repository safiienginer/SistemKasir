namespace SistemKasir.Data;

public class Pesanan
{
    public int pesanan_id { get; set; }
    public int kasir_id { get; set; }
    public int pelanggan_id { get; set; }
    public int pembayaran_id { get; set; } 
    public DateTime tanggal_pesanan { get; set; }
    public bool status { get; set; }
}