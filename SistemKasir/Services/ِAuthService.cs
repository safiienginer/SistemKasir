using System.Threading.Tasks;

namespace SistemKasir.Services
{
    public class AuthService
    {
        private readonly KasirServices _kasirService;
        private bool _isAuthenticated = false;
        private string _currentUser = "";

        public AuthService(KasirServices kasirService)
        {
            _kasirService = kasirService;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            try
            {
                var isValid = await _kasirService.ValidateLoginAsync(username, password);
                
                if (isValid)
                {
                    _isAuthenticated = true;
                    _currentUser = username;
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login error: {ex.Message}");
                return false;
            }
        }

        public Task LogoutAsync()
        {
            _isAuthenticated = false;
            _currentUser = "";
            return Task.CompletedTask;
        }

        public bool IsAuthenticated => _isAuthenticated;
        public string CurrentUser => _currentUser;
    }
}