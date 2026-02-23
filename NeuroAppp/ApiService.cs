using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public class ApiEndpoints
    {
        public const string QA_BASE_URL = "https://qa.neurotouch.co/";
        public const string PROD_BASE_URL = "https://reports.neurotouch.co/";
        
        // Using QA endpoints as requested
        public static readonly string LOGIN_URL = QA_BASE_URL + "?q=mobile_service/user/login";
        public static readonly string LOGOUT_URL = QA_BASE_URL + "?q=logoutmobileuser";
        public static readonly string CREDITS_URL = QA_BASE_URL + "?q=mobile_service/yostra/get_credits";
        public static readonly string DEVICE_CONFIG_URL = QA_BASE_URL + "?q=mobile_service/yostra/fetch_device";
        public static readonly string PATIENT_DETAILS_URL = QA_BASE_URL + "?q=mobile_service/yostra/patient_details";
        public static readonly string FETCH_UHID_URL = QA_BASE_URL + "?q=mobile_service/yostra/fetch_uhid";
        public static readonly string UPLOAD_URL = QA_BASE_URL + "?q=mobile_service/yostra/readings";
    }

    public class SessionManager
    {
        public static string SessionId { get; set; } = "";
        public static string SessionToken { get; set; } = "";
        public static string SessionName { get; set; } = "";
        public static string UserId { get; set; } = "";
        public static string Username { get; set; } = "";
        public static bool IsLoggedIn => !string.IsNullOrEmpty(SessionId) && !string.IsNullOrEmpty(SessionToken);
        
        public static void ClearSession()
        {
            SessionId = "";
            SessionToken = "";
            SessionName = "";
            UserId = "";
            Username = "";
        }
    }

    public class ApiService
    {
        private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext<ApiService>();
        private static readonly CookieContainer cookieContainer = new CookieContainer();
        private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler()
        {
            CookieContainer = cookieContainer
        })
        {
            Timeout = TimeSpan.FromMinutes(5) // Increase timeout to 5 minutes for large uploads
        };

        public static async Task<LoginResponse> LoginAsync(string username, string password)
        {
            _logger.Information("=== LoginAsync Function START ===");
            _logger.Debug("LoginAsync called with username: {Username}", string.IsNullOrEmpty(username) ? "[EMPTY]" : "[PROVIDED]");
            
            try
            {
                _logger.Debug("Preparing login request data");
                var requestData = new
                {
                    username = username,
                    password = password
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _logger.Information("Sending POST request to login endpoint: {LoginUrl}", ApiEndpoints.LOGIN_URL);
                var response = await httpClient.PostAsync(ApiEndpoints.LOGIN_URL, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                _logger.Information("Login API Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Login API Response Body: {ResponseBody}", responseJson);

                if (response.IsSuccessStatusCode)
                {
                    var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (loginResponse != null && loginResponse.User != null)
                    {
                        SessionManager.SessionId = loginResponse.Sessid ?? "";
                        SessionManager.SessionToken = loginResponse.Token ?? "";
                        SessionManager.SessionName = loginResponse.Session_name ?? "";
                        SessionManager.UserId = loginResponse.User.Uid ?? "";
                        SessionManager.Username = loginResponse.User.Name ?? "";
                        return loginResponse;
                    }
                    else
                    {
                        _logger.Warning("Login failed - No user in response");
                        return new LoginResponse { Error = "Login failed - Invalid response format" };
                    }
                }
                else
                {
                    _logger.Warning("Login failed - HTTP error: {StatusCode}", response.StatusCode);
                    return new LoginResponse { Error = $"Login failed - HTTP {response.StatusCode}" };
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Login exception: {ErrorMessage}", ex.Message);
                return new LoginResponse { Error = $"Login error: {ex.Message}" };
            }
        }        public static async Task<bool> LogoutAsync()
        {
            try
            {
                _logger.Information("Logout API Request - User ID: {UserId}, Session ID: {SessionId}", SessionManager.UserId, SessionManager.SessionId);

                var requestData = new
                {
                    user_id = SessionManager.UserId,
                    sid = SessionManager.SessionId
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", SessionManager.SessionToken);
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                _logger.Debug("Logout API Request URL: {LogoutUrl}", ApiEndpoints.LOGOUT_URL);
                _logger.Debug("Logout API Request Body: {RequestBody}", json);

                var response = await httpClient.PostAsync(ApiEndpoints.LOGOUT_URL, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                _logger.Information("Logout API Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Logout API Response Body: {ResponseBody}", responseJson);

                SessionManager.ClearSession();
                
                _logger.Information("Session cleared after logout");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Logout API Exception: {ErrorMessage}", ex.Message);
                SessionManager.ClearSession();
                return false;
            }
        }        public static async Task<int> GetCreditsAsync()
        {
            try
            {                // Try wrapping in "data" field since error says "Missing required argument data"
                var requestData = new
                {
                    data = JsonSerializer.Serialize(new
                    {
                        user_id = SessionManager.UserId,
                        sid = SessionManager.SessionId
                    })
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Set headers exactly like mobile app
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", SessionManager.SessionToken);
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                
                _logger.Debug("Credits API (Data Wrapper) Request URL: {CreditsUrl}", ApiEndpoints.CREDITS_URL);
                _logger.Debug("Credits API (Data Wrapper) Request Body: {RequestBody}", json);
                _logger.Debug("Credits API (Data Wrapper) Headers - X-CSRF-Token: {CsrfToken}", SessionManager.SessionToken);

                var response = await httpClient.PostAsync(ApiEndpoints.CREDITS_URL, content);
                var responseJson = await response.Content.ReadAsStringAsync();
                
                _logger.Information("Credits API (Data Wrapper) Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Credits API (Data Wrapper) Response Body: {ResponseBody}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Warning("Credits API (Data Wrapper) Error: HTTP {StatusCode}", response.StatusCode);
                    return 0;
                }

                var creditsResponse = JsonSerializer.Deserialize<CreditsResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                int credits = creditsResponse?.CreditsAsInt ?? 0;
                _logger.Information("Parsed Credits (Data Wrapper): {Credits}", credits);
                return credits;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Credits API (Data Wrapper) Exception: {ErrorMessage}", ex.Message);
                return 0;
            }
        }

        // Alternative approach if form data doesn't work - wrap in "data" parameter
        public static async Task<int> GetCreditsAsyncWithDataWrapper()
        {
            try
            {
                // Wrap parameters in "data" field as the error suggests
                var requestData = new
                {
                    data = new
                    {
                        user_id = SessionManager.UserId,
                        sid = SessionManager.SessionId
                    }
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Clear and set headers
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", SessionManager.SessionToken);

                _logger.Debug("Credits API (Data Wrapper) Request URL: {CreditsUrl}", ApiEndpoints.CREDITS_URL);
                _logger.Debug("Credits API (Data Wrapper) Request Body: {RequestBody}", json);
                _logger.Debug("Credits API (Data Wrapper) Headers - X-CSRF-Token: {CsrfToken}", SessionManager.SessionToken);

                var response = await httpClient.PostAsync(ApiEndpoints.CREDITS_URL, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                _logger.Information("Credits API (Data Wrapper) Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Credits API (Data Wrapper) Response Body: {ResponseBody}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Warning("Credits API (Data Wrapper) Error: HTTP {StatusCode}", response.StatusCode);
                    return 0;
                }

                var creditsResponse = JsonSerializer.Deserialize<CreditsResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return creditsResponse?.CreditsAsInt ?? 0;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Credits API (Data Wrapper) Exception: {ErrorMessage}", ex.Message);
                return 0;
            }
        }

        // Alternative approach - try the exact mobile app format
        public static async Task<int> GetCreditsAsyncMobileFormat()
        {
            try
            {
                // Try exact mobile app format from the documentation
                var requestData = new
                {
                    user_id = SessionManager.UserId,
                    sid = SessionManager.SessionId
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Set headers exactly like mobile app
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", SessionManager.SessionToken);
                
                // Ensure Content-Type is set correctly
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                _logger.Debug("Credits API (Mobile Format) Request URL: {CreditsUrl}", ApiEndpoints.CREDITS_URL);
                _logger.Debug("Credits API (Mobile Format) Request Body: {RequestBody}", json);
                _logger.Debug("Credits API (Mobile Format) Headers - X-CSRF-Token: {CsrfToken}", SessionManager.SessionToken);

                var response = await httpClient.PostAsync(ApiEndpoints.CREDITS_URL, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                _logger.Information("Credits API (Mobile Format) Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Credits API (Mobile Format) Response Body: {ResponseBody}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Warning("Credits API (Mobile Format) Error: HTTP {StatusCode}", response.StatusCode);
                    return 0;
                }

                var creditsResponse = JsonSerializer.Deserialize<CreditsResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });                int credits = creditsResponse?.CreditsAsInt ?? 0;
                _logger.Information("Parsed Credits (Mobile Format): {Credits}", credits);
                return credits;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Credits API (Mobile Format) Exception: {ErrorMessage}", ex.Message);
                return 0;
            }
        }        public static async Task<UploadResponse> UploadTestDataAsync(object testData)
        {
            try
            {
                _logger.Information("=== Upload API Start ===");
                
                // Normalize test data to match expected server format
                var normalizedTestData = DataNormalizer.NormalizeForServer(testData);
                
                var requestData = new
                {
                    user_id = SessionManager.UserId,
                    sid = SessionManager.SessionId,
                    data = normalizedTestData
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", SessionManager.SessionToken);
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                _logger.Debug("Upload API Request URL: {UploadUrl}", ApiEndpoints.UPLOAD_URL);
                _logger.Debug("Upload API Request Headers - X-CSRF-Token: {CsrfToken}", SessionManager.SessionToken);
                _logger.Debug("Upload API Request Body Length: {BodyLength} characters", json.Length);
                _logger.Debug("Upload API User ID: {UserId}, Session ID: {SessionId}", SessionManager.UserId, SessionManager.SessionId);
                
                // Log first 500 characters of request for debugging (truncate to avoid huge logs)
                string requestPreview = json.Length > 500 ? json.Substring(0, 500) + "..." : json;
                _logger.Debug("Upload API Request Body Preview: {RequestPreview}", requestPreview);
                
                // Extract and log PatientDetails section specifically
                try
                {
                    var parsedJson = JsonDocument.Parse(json);
                    if (parsedJson.RootElement.TryGetProperty("data", out var dataElement) &&
                        dataElement.TryGetProperty("Tests", out var testsElement) &&
                        testsElement.GetArrayLength() > 0)
                    {
                        var firstTest = testsElement[0];
                        if (firstTest.TryGetProperty("PatientDetails", out var patientDetailsElement))
                        {
                            _logger.Debug("=== PATIENT DETAILS IN UPLOAD JSON ===");
                            _logger.Debug("PatientDetails JSON: {PatientDetailsJson}", patientDetailsElement.GetRawText());
                            _logger.Debug("=== END PATIENT DETAILS ===");
                        }
                        else
                        {
                            _logger.Warning("WARNING: PatientDetails property not found in test object");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "Error parsing JSON for PatientDetails debug: {ErrorMessage}", ex.Message);
                }
                
                _logger.Debug("Upload API - Sending POST request to server");
                
                var response = await httpClient.PostAsync(ApiEndpoints.UPLOAD_URL, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                _logger.Information("Upload API Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Upload API Response Body: {ResponseBody}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Warning("Upload API Error: HTTP {StatusCode}", response.StatusCode);
                    _logger.Warning("=== Upload API Complete - HTTP ERROR ===");
                    return new UploadResponse { Error = $"HTTP {response.StatusCode}" };
                }

                _logger.Debug("Upload API - Parsing response JSON");
                
                UploadResponse uploadResponse;
                try
                {
                    uploadResponse = JsonSerializer.Deserialize<UploadResponse>(responseJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new UploadResponse();
                }
                catch (JsonException jsonEx)
                {
                    _logger.Error(jsonEx, "JSON parsing failed, raw response: {ResponseBody}", responseJson);
                    
                    // Try to extract basic info manually for debugging
                    uploadResponse = new UploadResponse();
                    if (responseJson.Contains("\"status\""))
                    {
                        // Try to manually parse status for debugging
                        try
                        {
                            using JsonDocument doc = JsonDocument.Parse(responseJson);
                            if (doc.RootElement.TryGetProperty("status", out JsonElement statusElement))
                            {
                                uploadResponse.StatusRaw = statusElement;
                                _logger.Debug("Manually extracted status: {StatusElement} (Type: {StatusType})", statusElement, statusElement.ValueKind);
                            }
                        }
                        catch (Exception manualEx)
                        {
                            _logger.Error(manualEx, "Manual parsing also failed: {ErrorMessage}", manualEx.Message);
                        }
                    }
                    
                    uploadResponse.Error = $"JSON parsing error: {jsonEx.Message}";
                }

                _logger.Information("Upload API Parsed Status: {Status}", uploadResponse.Status);
                _logger.Debug("Upload API PDF Report Available: {ReportAvailable}", (uploadResponse.Report != null && uploadResponse.Report.Length > 0));
                
                if (uploadResponse.Test_ids != null && uploadResponse.Test_ids.Length > 0)
                {
                    _logger.Information("Upload API Test IDs: [{TestIds}]", string.Join(", ", uploadResponse.Test_ids));
                }

                _logger.Information("=== Upload API Complete - SUCCESS ===");
                return uploadResponse;
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || ex.Message.Contains("timeout"))
            {
                _logger.Error(ex, "Upload API Timeout: {ErrorMessage}", ex.Message);
                _logger.Warning("=== Upload API Complete - TIMEOUT ===");
                return new UploadResponse { Error = "Upload timeout - server took too long to respond. Please try again." };
            }
            catch (JsonException ex)
            {
                _logger.Error(ex, "Upload API JSON Parse Error: {ErrorMessage}", ex.Message);
                _logger.Warning("=== Upload API Complete - JSON ERROR ===");
                return new UploadResponse { Error = "Server returned invalid response format. Please try again." };
            }
            catch (HttpRequestException ex)
            {
                _logger.Error(ex, "Upload API Network Error: {ErrorMessage}", ex.Message);
                _logger.Warning("=== Upload API Complete - NETWORK ERROR ===");
                return new UploadResponse { Error = "Network error - please check your internet connection and try again." };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Upload API Exception: {ErrorMessage}. Stack Trace: {StackTrace}", ex.Message, ex.StackTrace);
                _logger.Warning("=== Upload API Complete - EXCEPTION ===");
                return new UploadResponse { Error = ex.Message };
            }
        }

        // GET approach - some APIs might expect GET instead of POST
        public static async Task<int> GetCreditsAsyncGET()
        {
            try
            {
                var url = $"{ApiEndpoints.CREDITS_URL}&user_id={SessionManager.UserId}&sid={SessionManager.SessionId}";

                // Clear and set headers
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", SessionManager.SessionToken);
                httpClient.DefaultRequestHeaders.Add("User-Agent", "NeuroApp/1.0");

                _logger.Debug("Credits API (GET) Request URL: {RequestUrl}", url);
                _logger.Debug("Credits API (GET) Headers - X-CSRF-Token: {CsrfToken}", SessionManager.SessionToken);

                var response = await httpClient.GetAsync(url);
                var responseJson = await response.Content.ReadAsStringAsync();

                _logger.Information("Credits API (GET) Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Credits API (GET) Response Body: {ResponseBody}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Warning("Credits API (GET) Error: HTTP {StatusCode}", response.StatusCode);
                    return 0;
                }

                var creditsResponse = JsonSerializer.Deserialize<CreditsResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });                int credits = creditsResponse?.CreditsAsInt ?? 0;
                _logger.Information("Parsed Credits (GET): {Credits}", credits);
                return credits;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Credits API (GET) Exception: {ErrorMessage}", ex.Message);
                return 0;
            }
        }        public static async Task<PatientDetailsResponse> GetPatientDetailsAsync()
        {
            try
            {
                _logger.Information("=== Patient Details API Start ===");
                
                // Wrap parameters in "data" field like the Credits API
                var requestData = new
                {
                    data = JsonSerializer.Serialize(new
                    {
                        user_id = SessionManager.UserId,
                        sid = SessionManager.SessionId
                    })
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", SessionManager.SessionToken);
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                _logger.Debug("Patient Details API Request URL: {PatientDetailsUrl}", ApiEndpoints.PATIENT_DETAILS_URL);
                _logger.Debug("Patient Details API Request Body: {RequestBody}", json);

                var response = await httpClient.PostAsync(ApiEndpoints.PATIENT_DETAILS_URL, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                _logger.Information("Patient Details API Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Patient Details API Response Body: {ResponseBody}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Warning("Patient Details API Error: HTTP {StatusCode}", response.StatusCode);
                    _logger.Warning("=== Patient Details API Complete - HTTP ERROR ===");
                    return new PatientDetailsResponse { Error = $"HTTP {response.StatusCode}" };
                }                var patientDetailsResponse = JsonSerializer.Deserialize<PatientDetailsResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new PatientDetailsResponse();

                _logger.Information("Patient Details API Parsed Status: {Status}", patientDetailsResponse.Status);
                _logger.Information("Patient Details API Clinicians Count: {ClinicianCount}", patientDetailsResponse.Clinician?.Count ?? 0);
                _logger.Information("Patient Details API Patients Count: {PatientCount}", patientDetailsResponse.Patient?.Length ?? 0);

                _logger.Information("=== Patient Details API Complete - SUCCESS ===");
                return patientDetailsResponse;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Patient Details API Exception: {ErrorMessage}. Stack Trace: {StackTrace}", ex.Message, ex.StackTrace);
                _logger.Warning("=== Patient Details API Complete - EXCEPTION ===");
                return new PatientDetailsResponse { Error = ex.Message };
            }
        }        public static async Task<FetchUhidResponse> FetchUhidAsync(string uhid)
        {
            try
            {
                _logger.Information("=== Fetch UHID API Start ===");
                _logger.Information("Fetch UHID API - UHID: {Uhid}", uhid);
                
                // Wrap parameters in "data" field like the Credits API
                var requestData = new
                {
                    data = JsonSerializer.Serialize(new
                    {
                        user_id = SessionManager.UserId,
                        sid = SessionManager.SessionId,
                        uhid = uhid
                    })
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", SessionManager.SessionToken);
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                _logger.Debug("Fetch UHID API Request URL: {FetchUhidUrl}", ApiEndpoints.FETCH_UHID_URL);
                _logger.Debug("Fetch UHID API Request Body: {RequestBody}", json);

                var response = await httpClient.PostAsync(ApiEndpoints.FETCH_UHID_URL, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                _logger.Information("Fetch UHID API Response Status: {StatusCode}", response.StatusCode);
                _logger.Debug("Fetch UHID API Response Body: {ResponseBody}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Warning("Fetch UHID API Error: HTTP {StatusCode}", response.StatusCode);
                    _logger.Warning("=== Fetch UHID API Complete - HTTP ERROR ===");
                    return new FetchUhidResponse { Error = $"HTTP {response.StatusCode}" };
                }

                var uhidResponse = JsonSerializer.Deserialize<FetchUhidResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new FetchUhidResponse();

                _logger.Information("Fetch UHID API Parsed Status: {Status}", uhidResponse.Status);
                if (uhidResponse.Data != null)
                {
                    _logger.Information("Fetch UHID API Patient Found - Name: {PatientName}, Age: {PatientAge}", 
                        uhidResponse.Data.PatientName, uhidResponse.Data.PatientAge);
                }

                _logger.Information("=== Fetch UHID API Complete - SUCCESS ===");

                return uhidResponse;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Fetch UHID API Exception: {ErrorMessage}. Stack Trace: {StackTrace}", ex.Message, ex.StackTrace);
                _logger.Warning("=== Fetch UHID API Complete - EXCEPTION ===");
                return new FetchUhidResponse { Error = ex.Message };
            }
        }

        // Alias method for backward compatibility
        public static async Task<FetchUhidResponse> FetchUhidDetailsAsync(string uhid)
        {
            return await FetchUhidAsync(uhid);
        }
    }

    // Response Models
    public class LoginResponse
    {
        public User? User { get; set; }
        public string? Sessid { get; set; }
        public string? Session_name { get; set; }
        public string? Token { get; set; }
        public string? Error { get; set; }
    }

    public class User
    {
        public string? Uid { get; set; }
        public string? Name { get; set; }
        public Dictionary<string, string>? Roles { get; set; }
    }    public class CreditsResponse
    {
        public int Status { get; set; }
        public string? Credits { get; set; }  // API returns credits as string
        
        // Helper property to get credits as integer
        public int CreditsAsInt => int.TryParse(Credits, out int result) ? result : 0;
    }    public class UploadResponse
    {
        private object? _status;
        
        [JsonPropertyName("status")]
        public object? StatusRaw 
        { 
            get => _status; 
            set => _status = value;
        }
          // Helper property to get status as integer regardless of JSON type
        [JsonIgnore]
        public int Status
        { 
            get 
            {
                if (_status == null) return 0;
                
                // Handle JsonElement (when deserializing from JSON)
                if (_status is JsonElement element)
                {
                    if (element.ValueKind == JsonValueKind.Number)
                    {
                        return element.TryGetInt32(out int intVal) ? intVal : 0;
                    }
                    if (element.ValueKind == JsonValueKind.String)
                    {
                        string strVal = element.GetString() ?? "";
                        return int.TryParse(strVal, out int parsedVal) ? parsedVal : 0;
                    }
                }
                
                // Handle direct integer
                if (_status is int directInt)
                {
                    return directInt;
                }
                
                // Handle string
                if (_status is string str)
                {
                    return int.TryParse(str, out int parsedVal) ? parsedVal : 0;
                }
                
                return 0;
            }
        }
        
        public string[]? Test_ids { get; set; }
        public PdfReport[][]? Report { get; set; }
        public string? Error { get; set; }
    }

    public class PdfReport
    {
        public string? Pdf { get; set; }
    }    public class PatientDetailsResponse
    {
        public int Status { get; set; }
        public Dictionary<string, string>? Clinician { get; set; }
        public PatientInfo[]? Patient { get; set; }
        public string? Error { get; set; }
    }    public class PatientInfo
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Title { get; set; }
        public string? Gender { get; set; }
        public string? Uhid { get; set; }
        public string? Age { get; set; }
        public string? Dob { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
    }

    public class FetchUhidResponse
    {
        public string? Status { get; set; }
        public string? Message { get; set; }
        public PatientData? Data { get; set; }
        public string? Consultation_id { get; set; }
        public string? Error { get; set; }
    }

    public class PatientData
    {
        public string? PatientTitle { get; set; }
        public string? PatientName { get; set; }
        public string? PatientGender { get; set; }
        public string? PatientUhid { get; set; }
        public string? PatientAge { get; set; }
        public string? PatientDob { get; set; }
        public string? PatientMobile { get; set; }
        public string? PatientEmail { get; set; }
    }
}
