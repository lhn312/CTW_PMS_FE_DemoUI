using Newtonsoft.Json;

namespace CTW_PMS_FE.Models.Auth;

public class LoginResponse
{
    [JsonProperty("accessToken")]
    public string AccessToken { get; set; }
    [JsonProperty("refreshToken")]
    public string RefreshToken { get; set; }
    [JsonProperty("expiresIn")]
    public int ExpiresIn { get; set; }
    [JsonProperty("userName")]
    public string UserName { get; set; }
    [JsonProperty("roles")]
    public List<string> Roles { get; set; }
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; }
}
