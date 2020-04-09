namespace ProjectY.Core.DTOs
{
    public class InitiatePasswordResetResponseDTO
    {
        public long QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}