namespace Application.Common.Dtos
{
    public class UserBriefDto
    {
        public string IdentityId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
