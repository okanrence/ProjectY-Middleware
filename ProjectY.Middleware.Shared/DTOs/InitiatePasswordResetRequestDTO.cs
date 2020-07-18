namespace ProjectY.Middleware.Shared.DTOs
{
    public class InitiatePasswordResetRequestDTO
    {
        public string DeviceId { get; set; }
        public string Username { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
            if (string.IsNullOrEmpty(Username))
            {
                sourceModel = "Username";
                return false;
            }
            return true;
        }
    }
}