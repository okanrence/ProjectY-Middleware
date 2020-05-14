using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiatePasswordResetResponseDTO
    {
        public string PhoneNumber { get; set; }
        public QuestionDTO Question { get; set; }
    }
}