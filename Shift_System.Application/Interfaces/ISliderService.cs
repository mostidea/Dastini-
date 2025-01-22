using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public class CreateSliderDto
    {
        public Guid BannerId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public IFormFile? ImageFile { get; set; } // Tek görsel dosya
    }

    public interface ISliderService
    {
        Task<Result<List<Slider>>> GetSliders();
        Task<Result<Guid>> DeleteBanner(Guid id);
        Task<Result<Guid>> DeleteSlider(Guid id);
        Task<Result<Guid>> AddSlider(CreateSliderDto slider);
        Task<Result<List<Slider>>> GetSlidersByBannerId(Guid id);
    }

    public class SliderService : ISliderService
    {
        private readonly IUnitOfWork _UnitOfWork;

        public SliderService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> AddSlider(CreateSliderDto dto)
        {
            var uniqueFileName = $"{Guid.NewGuid()}_{dto.ImageFile.FileName}";
            var slider = new Slider
            {
                BannerId = dto.BannerId,
                Name = dto.Name,
                Description = dto.Description,
                ImageUrl = "~/uploads/BannersSliders/" + uniqueFileName,
                Status = true,
            };
            await _UnitOfWork.Repository<Slider>().AddAsync(slider);
            await _UnitOfWork.Save(new CancellationToken());
            if (dto.ImageFile == null || dto.ImageFile.Length == 0)
            {
                return Result<Guid>.Failure(Messages.Required_Field_Missing_TR); // Görsel zorunlu
            }
            var uploadFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "BannersSliders");
            Directory.CreateDirectory(uploadFolderPath);
            var fileExtension = Path.GetExtension(dto.ImageFile.FileName).ToLowerInvariant();
            var allowedImageExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".gif" };
            if (!allowedImageExtensions.Contains(fileExtension))
            {
                return Result<Guid>.Failure(Messages.Invalid_File_Type_TR); // Geçersiz format
            }
            var filePath = Path.Combine(uploadFolderPath, uniqueFileName);
            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.ImageFile.CopyToAsync(stream, new CancellationToken());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Dosya yüklenirken hata oluştu: {ex.Message}");
                throw new Exception(Messages.Unexpected_Error_TR, ex);
            }
            return await Result<Guid>.SuccessAsync(Messages.Added_Success_TR);
        }

        public async Task<Result<Guid>> DeleteBanner(Guid id)
        {
            var findBanner = await _UnitOfWork.Repository<Banner>().Entities.Include(b => b.Sliders).FirstOrDefaultAsync(x => x.Id == id);
            if (findBanner == null)
            {
                return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
            }
            foreach (var slider in findBanner.Sliders)
            {
                var filePath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "BannersSliders", Path.GetFileName(slider.ImageUrl));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            await _UnitOfWork.Repository<Banner>().DeleteAsync(findBanner);
            await _UnitOfWork.Save(new CancellationToken());
            return await Result<Guid>.SuccessAsync(Messages.Deleted_Success_TR);
        }

        public async Task<Result<Guid>> DeleteSlider(Guid id)
        {
            var findSlider = await _UnitOfWork.Repository<Slider>().Entities.FirstOrDefaultAsync(x => x.Id == id);
            if (findSlider == null)
            {
                return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
            }
            await _UnitOfWork.Repository<Slider>().DeleteAsync(findSlider);
            await _UnitOfWork.Save(new CancellationToken());
            var filePath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "BannersSliders", Path.GetFileName(findSlider.ImageUrl));
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            return await Result<Guid>.SuccessAsync(Messages.Deleted_Success_TR);
        }

        public async Task<Result<List<Slider>>> GetSliders()
        {
            var _result = await _UnitOfWork.Repository<Slider>().Entities.Include(x => x.Banner).ToListAsync();
            return await Result<List<Slider>>.SuccessAsync(_result, Messages.Data_Listed);
        }

        public async Task<Result<List<Slider>>> GetSlidersByBannerId(Guid id)
        {
            var _result = await _UnitOfWork.Repository<Slider>().Entities.Where(x => x.BannerId == id).Include(x => x.Banner).ToListAsync();
            return await Result<List<Slider>>.SuccessAsync(_result, Messages.Data_Listed);
        }
    }
}
