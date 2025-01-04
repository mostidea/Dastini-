using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Services
{
    public class WebSiteSettingService
    {
        private readonly ApplicationDbContext _dbContext;

        public WebSiteSettingService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ServiceResult> UpdateSettingAsync(Guid id, string value, IFormFile? file)
        {
            var findData = await _dbContext.WebSiteSettings.FindAsync(id);
            if (findData == null)
            {
                return new ServiceResult(false, Messages.Data_Not_Found_TR);
            }

            if (file != null && file.Length > 0)
            {
                if (!string.IsNullOrEmpty(findData.Value) && findData.Value.StartsWith("/uploads/"))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", findData.Value.TrimStart('/'));
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                    }
                }

                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadsPath, uniqueFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                findData.Value = $"/uploads/{uniqueFileName}";
            }
            else if (!string.IsNullOrEmpty(value))
            {
                findData.Value = value;
            }

            _dbContext.Update(findData);
            await _dbContext.SaveChangesAsync();
            return new ServiceResult(true, Messages.Updated_Success_TR);
        }
    }

    public class ServiceResult
    {
        public bool Success { get; }
        public string Message { get; }

        public ServiceResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }

}
