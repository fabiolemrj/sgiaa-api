namespace SGIAA.Application.Auth.Dtos;

public record TokenResponse(string AccessToken, string RefreshToken, DateTime ExpiraEm);
