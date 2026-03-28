using ImageUploadApp.Data;
using ImageUploadApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImageUploadApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GalleryApiController : ControllerBase
    {
        private readonly ImageDbContext imageDbContext;

        public GalleryApiController(ImageDbContext imageDbContext)
        {
            this.imageDbContext = imageDbContext;
        }

        [HttpGet]
        public IActionResult GetImages()
        {
            var images = imageDbContext.Images.ToList();
            return Ok(images);
        }

        [HttpGet("{id}")]
        public IActionResult GetImage(int id)
        {
            var image = imageDbContext.Images.Find(id);

            if (image == null)
                return NotFound();

            return Ok(image);
        }

        [HttpPost]
        public IActionResult Upload(IFormFile file)
        {
            if (file == null)
                return BadRequest();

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
            imageDbContext.SaveChanges();

            return Ok(image);
        }
    }
}
