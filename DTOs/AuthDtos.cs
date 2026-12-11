namespace TiendaOnlineAPI.DTOs;
public record LoginDto(string Email,string Password);
public record RegisterDto(string Nombre,string Email,string Password);
public record LoginResponseDto(string Token,DateTime Expira,string Nombre);
