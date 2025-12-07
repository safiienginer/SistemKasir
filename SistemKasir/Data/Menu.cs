using System.ComponentModel.DataAnnotations;

namespace SistemKasir.Data;

public class Menu
{
    public int menu_id { get; set; }
   
    public int? kategori_id { get; set; }
    
    public string nama_menu { get; set; }
    public decimal harga { get; set; }
    public bool status { get; set; }
}