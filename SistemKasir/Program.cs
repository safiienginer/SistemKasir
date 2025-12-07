using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using SistemKasir;
using SistemKasir.Services;
using TG.Blazor.IndexedDB;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Fluent UI
builder.Services.AddFluentUIComponents();

// IndexedDB
var dbName = "SistemKasirDB";
builder.Services.AddIndexedDB(dbStore =>
{
    dbStore.DbName = dbName;
    dbStore.Version = 1;
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "Kasir",
        PrimaryKey = new IndexSpec { Name = "kasir_id", KeyPath = "kasir_id", Auto = true },
        Indexes = new List<IndexSpec>
        {
            new IndexSpec { Name = "kasirName", KeyPath = "kasirName", Unique = false },
            new IndexSpec { Name = "UserName", KeyPath = "UserName", Unique = true }, // Username harus unik
            new IndexSpec { Name = "Password", KeyPath = "Password", Unique = false }
        }
    });
    // Store untuk KategoriMenu
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "KategoriMenu",
        PrimaryKey = new IndexSpec { Name = "kategori_id", KeyPath = "kategori_id", Auto = true },
        Indexes = new List<IndexSpec>
        {
            new IndexSpec { Name = "nama_kategori", KeyPath = "nama_kategori", Unique = false }
        }
    });

    // Store untuk Menu
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "Menu",
        PrimaryKey = new IndexSpec { Name = "menu_id", KeyPath = "menu_id", Auto = true },
        Indexes = new List<IndexSpec>
        {
            new IndexSpec { Name = "kategori_id", KeyPath = "kategori_id", Unique = false },
            new IndexSpec { Name = "nama_kategori", KeyPath = "nama_kategori", Unique = false },
            new IndexSpec { Name = "harga", KeyPath = "harga", Unique = false }
        }
    });

    // Store untuk Pelanggan
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "Pelanggan",
        PrimaryKey = new IndexSpec { Name = "PelangganID", KeyPath = "PelangganID", Auto = true },
        Indexes = new List<IndexSpec>
        {
            new IndexSpec { Name = "PelangganName", KeyPath = "PelangganName", Unique = false }
        }
    });

    // Store untuk Pesanan
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "Pesanan",
        PrimaryKey = new IndexSpec { Name = "pesanan_id", KeyPath = "pesanan_id", Auto = true },
        Indexes = new List<IndexSpec>
        {
            new IndexSpec { Name = "kasir_id", KeyPath = "kasir_id", Unique = false },
            new IndexSpec { Name = "pelanggan_id", KeyPath = "pelanggan_id", Unique = false },
            new IndexSpec { Name = "tanggal_pesanan", KeyPath = "tanggal_pesanan", Unique = false }
        }
    });

    // Store untuk DetailPesanan
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "DetailPesanan",
        PrimaryKey = new IndexSpec { Name = "detail_id", KeyPath = "detail_id", Auto = true },
        Indexes = new List<IndexSpec>
        {
            new IndexSpec { Name = "pesanan_id", KeyPath = "pesanan_id", Unique = false },
            new IndexSpec { Name = "menu_id", KeyPath = "menu_id", Unique = false }
        }
    });

    // Store untuk Pembayaran
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "Pembayaran",
        PrimaryKey = new IndexSpec { Name = "pembayaran_id", KeyPath = "pembayaran_id", Auto = true },
        Indexes = new List<IndexSpec>
        {
            new IndexSpec { Name = "pesanan_id", KeyPath = "pesanan_id", Unique = false }
        }
    });
});

// Register semua Services
builder.Services.AddScoped<KategoriMenuServices>();
builder.Services.AddScoped<MenuServices>();
builder.Services.AddScoped<PelangganServices>();
builder.Services.AddScoped<PesananServices>();
builder.Services.AddScoped<DetailPesananServices>();
builder.Services.AddScoped<PembayaranServices>();
builder.Services.AddScoped<KasirServices>();
builder.Services.AddScoped<InitializationService>();
builder.Services.AddScoped<AuthService>();

// HTTP Client
builder.Services.AddScoped(sp => new HttpClient { 
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) 
});

await builder.Build().RunAsync();