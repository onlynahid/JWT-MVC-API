using Microsoft.AspNetCore.Mvc;
using MVCApp.UI.Models;
using System.Text;
using System.Text.Json;
using System.Net;

namespace MVCApp.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AccountController> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiBaseUrl;

        public AccountController(HttpClient httpClient, ILogger<AccountController> logger, IWebHostEnvironment environment, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _environment = environment;
            _apiBaseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? "http://localhost:5000";
            
            // Configure HttpClient timeout
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public IActionResult Index()
        {
            return View();
        }

        // Test endpoint to check API connectivity
        public async Task<IActionResult> TestApi()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/Auth/test");
                ViewBag.ApiStatus = response.IsSuccessStatusCode ? "Connected" : $"Error: {response.StatusCode}";
                ViewBag.ApiUrl = _apiBaseUrl;
            }
            catch (Exception ex)
            {
                ViewBag.ApiStatus = $"Connection failed: {ex.Message}";
                ViewBag.ApiUrl = _apiBaseUrl;
            }
            
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var registerData = new
                {
                    email = model.Email,
                    username = model.Username,
                    password = model.Password
                };

                var json = JsonSerializer.Serialize(registerData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _logger.LogInformation("Attempting to register user with email: {Email}", model.Email);
                
                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/api/Auth/register", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Registration successful for user: {Email}", model.Email);
                    TempData["SuccessMessage"] = "Registration successful! Please login.";
                    return RedirectToAction("Login");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Registration failed for {Email}. Status: {StatusCode}, Error: {Error}", 
                        model.Email, response.StatusCode, errorContent);
                    
                    if (response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        // Try to parse the error response
                        try
                        {
                            var errorResponse = JsonSerializer.Deserialize<AuthResponse>(errorContent, new JsonSerializerOptions 
                            { 
                                PropertyNameCaseInsensitive = true 
                            });
                            ModelState.AddModelError("", errorResponse?.Message ?? "Registration failed. Please try again.");
                        }
                        catch
                        {
                            ModelState.AddModelError("", "Registration failed. Please check your input and try again.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", $"Server error. Please try again later. (Status: {response.StatusCode})");
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Network error during registration for {Email}", model.Email);
                ModelState.AddModelError("", "Cannot connect to the server. Please check if the API is running and try again.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Request timeout during registration for {Email}", model.Email);
                ModelState.AddModelError("", "Request timed out. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during registration for {Email}", model.Email);
                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Redirect to home if already authenticated
            if (IsAuthenticated())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var loginData = new
                {
                    email = model.Email,
                    password = model.Password
                };

                var json = JsonSerializer.Serialize(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _logger.LogInformation("Attempting to login user with email: {Email}", model.Email);
                _logger.LogInformation("Making request to: {Url}", $"{_apiBaseUrl}/api/Auth/login");

                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/api/Auth/login", content);
                
                _logger.LogInformation("Login response status: {StatusCode}", response.StatusCode);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Login response content: {Content}", responseContent);
                    
                    var authResponse = JsonSerializer.Deserialize<AuthResponse>(responseContent, new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });

                    if (authResponse?.Success == true)
                    {
                        _logger.LogInformation("Login successful for user: {Email}", model.Email);
                        
                        // Store authentication info in secure HTTP-only cookies
                        SetAuthenticationCookies(authResponse);

                        TempData["SuccessMessage"] = "Login successful! Welcome back.";
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        _logger.LogWarning("Login failed for {Email}: {Message}", model.Email, authResponse?.Message);
                        ModelState.AddModelError("", authResponse?.Message ?? "Login failed. Please try again.");
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Login failed for {Email}. Status: {StatusCode}, Error: {Error}", 
                        model.Email, response.StatusCode, errorContent);
                    
                    if (response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        // Try to parse the error response
                        try
                        {
                            var errorResponse = JsonSerializer.Deserialize<AuthResponse>(errorContent, new JsonSerializerOptions 
                            { 
                                PropertyNameCaseInsensitive = true 
                            });
                            ModelState.AddModelError("", errorResponse?.Message ?? "Invalid email or password.");
                        }
                        catch
                        {
                            ModelState.AddModelError("", "Invalid email or password.");
                        }
                    }
                    else if (response.StatusCode == HttpStatusCode.NotFound)
                    {
                        ModelState.AddModelError("", "API endpoint not found. Please check the server configuration.");
                    }
                    else
                    {
                        ModelState.AddModelError("", $"Server error. Please try again later. (Status: {response.StatusCode})");
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Network error during login for {Email}", model.Email);
                ModelState.AddModelError("", "Cannot connect to the server. Please check if the API is running and try again.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Request timeout during login for {Email}", model.Email);
                ModelState.AddModelError("", "Request timed out. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login for {Email}", model.Email);
                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            // Clear authentication cookies
            ClearAuthenticationCookies();

            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }

        private bool IsAuthenticated()
        {
            return !string.IsNullOrEmpty(Request.Cookies["AuthToken"]);
        }

        private void SetAuthenticationCookies(AuthResponse authResponse)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = !_environment.IsDevelopment(), // Use HTTPS in production, allow HTTP in development
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(1) // Token expires in 1 day
            };

            Response.Cookies.Append("AuthToken", authResponse.Token ?? "", cookieOptions);
            Response.Cookies.Append("Username", authResponse.Username ?? "", cookieOptions);
            Response.Cookies.Append("UserEmail", authResponse.Email ?? "", cookieOptions);
            Response.Cookies.Append("UserRole", authResponse.Role ?? "", cookieOptions);
        }

        private void ClearAuthenticationCookies()
        {
            Response.Cookies.Delete("AuthToken");
            Response.Cookies.Delete("Username");
            Response.Cookies.Delete("UserEmail");
            Response.Cookies.Delete("UserRole");
        }
    }

    // Helper class for deserializing API response
    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
