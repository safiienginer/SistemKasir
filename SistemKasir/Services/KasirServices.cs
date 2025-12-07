using TG.Blazor.IndexedDB;
using SistemKasir.Data;

namespace SistemKasir.Services
{
    public class KasirServices
    {
        private readonly IndexedDBManager _dbManager;
        private bool _initialized = false;

        public KasirServices(IndexedDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        // GANTI NAMA METHOD INI
        public async Task InitializeKasirDatabaseAsync()
        {
            if (_initialized) return;
            
            await Task.Delay(1000);
            
            try
            {
                var count = await GetKasirCountAsync();
                
                if (count == 0)
                {
                    await CreateDefaultAdminUserAsync();
                }
                
                _initialized = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing KasirServices: {ex.Message}");
            }
        }

        private async Task<int> GetKasirCountAsync()
        {
            try
            {
                var records = await _dbManager.GetRecords<Kasir>("Kasir");
                return records?.Count() ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        private async Task CreateDefaultAdminUserAsync()
        {
            try
            {
                var admin = new Kasir
                {
                    kasirName = "Administrator",
                    UserName = "admin",
                    Password = "admin123"
                };
                
                await _dbManager.AddRecord(new StoreRecord<Kasir>
                {
                    Storename = "Kasir",
                    Data = admin
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating admin: {ex.Message}");
            }
        }

        public async Task<List<Kasir>> GetAllKasirAsync()
        {
            await InitializeKasirDatabaseAsync();
            
            try
            {
                var records = await _dbManager.GetRecords<Kasir>("Kasir");
                return records?.ToList() ?? new List<Kasir>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetAllKasirAsync: {ex.Message}");
                return new List<Kasir>();
            }
        }

        public async Task AddKasirAsync(Kasir kasir)
        {
            await InitializeKasirDatabaseAsync();
            
            try
            {
                await _dbManager.AddRecord(new StoreRecord<Kasir>
                {
                    Storename = "Kasir",
                    Data = kasir
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error AddKasirAsync: {ex.Message}");
            }
        }

        public async Task<Kasir> GetKasirByUserNameAsync(string userName)
        {
            await InitializeKasirDatabaseAsync();
            
            try
            {
                var allKasir = await GetAllKasirAsync();
                return allKasir.FirstOrDefault(k => k.UserName == userName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetKasirByUserNameAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> ValidateLoginAsync(string username, string password)
        {
            var kasir = await GetKasirByUserNameAsync(username);
            return kasir != null && kasir.Password == password;
        }
    }
}