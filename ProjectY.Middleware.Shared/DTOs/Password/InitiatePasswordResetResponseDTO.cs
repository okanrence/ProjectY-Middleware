using ProjectY.Middleware.Shared.DTOs;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class InitiatePasswordResetResponseDTO
    {
        public string PhoneNumber { get; set; }
        public QuestionDTO Question { get; set; }
    }
}