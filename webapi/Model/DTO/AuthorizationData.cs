namespace webapi.Model.DTO;

public record AuthorizationData(string Username, string Password);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);