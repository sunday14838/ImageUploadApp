using ImageUploadApp.Data;
using ImageUploadApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace ImageUploadApp.Controllers
{
    public class GalleryController : Controller
    {
        private readonly ImageDbContext imageDbContext;

        public GalleryController(ImageDbContext imageDbContext)
        {
            this.imageDbContext = imageDbContext;
        }

        public async Task<IActionResult> Index()
        {
            var images = await imageDbContext.Images.ToListAsync();
            return View(images);
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadAsync(IFormFile file)
        {
            if (file != null)
            {
                var fileName = Path.GetFileName(file.FileName);
                var filePath = Path.Combine("wwwroot/images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                var image = new Image
                {
                    FileName = fileName,
                    FilePath = "/images/" + fileName
                };

                imageDbContext.Images.Add(image);
                await imageDbContext.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
