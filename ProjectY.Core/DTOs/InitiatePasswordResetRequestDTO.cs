namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiatePasswordResetRequestDTO
    {
        public string DeviceId { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
            if (string.IsNullOrEmpty(PhoneNumber))
            {
                sourceModel = "Phone number";
                return false;
            }
            return true;
        }
    }
}