namespace SistemKasir.Data;

public class DetailPesanan
{
    public int detail_id{set;get;}
    public int menu_id{set;get;}
    public int Pesanan_id{set;get;}
    public int jumlah { set; get; }
    public decimal subtotal{set;get;}
    public bool custom_pesanan { set; get; }
    public string catatan {set; get; }
}