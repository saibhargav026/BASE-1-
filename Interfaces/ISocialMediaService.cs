using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;

public interface ISocialMediaService
{
    Task<List<SocialMedia>> GetAllPostsAsync();
    SocialMediaDashboardStats GetDashboardStats(List<SocialMedia> data);
    byte[] GenerateSocialMediaSampleExcel();
    Task<(int SuccessCount, string ErrorMessage)> UploadSocialMediaExcelAsync(Stream fileStream);
    Task<List<string>> GetDistinctDepartmentsAsync();
}

