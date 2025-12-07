using System.Threading.Tasks;

namespace SistemKasir.Services
{
    public class InitializationService
    {
        private readonly KasirServices _kasirService;

        public InitializationService(KasirServices kasirService)
        {
            _kasirService = kasirService;
        }

        public async Task InitializeDatabaseAsync()
        {
            Console.WriteLine("Initializing database...");
            
            // Tunggu IndexedDB siap
            await Task.Delay(1000);
            
            // Cek dan buat admin user jika belum ada
            var admin = await _kasirService.GetKasirByUserNameAsync("admin");
            if (admin == null)
            {
                var newAdmin = new Data.Kasir
                {
                    kasirName = "Administrator",
                    UserName = "admin",
                    Password = "admin123"
                };
                await _kasirService.AddKasirAsync(newAdmin);
                Console.WriteLine("Admin user created successfully");
            }
            else
            {
                Console.WriteLine("Admin user already exists");
            }
            
            Console.WriteLine("Database initialization completed");
        }
    }
}