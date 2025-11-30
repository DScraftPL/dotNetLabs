using ImageMagick;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;

namespace LabyZDotNeta4.Pages
{
    public class UploadModel : PageModel
    {

        [BindProperty]
        public required IFormFile Upload { get; set; }
        private string imagesDir;
        private static MagickImage watermark = new MagickImage("watermark.png");

        public UploadModel(IWebHostEnvironment temp)
        {
            imagesDir = Path.Combine(temp.WebRootPath, "images");

        }

        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if(watermark == null)
            {
                return StatusCode(500, "NO WATERMARK FILE");
            }
            if (Upload != null)
            {
                string extension = ".jpg";
                switch (Upload.ContentType)
                {
                    case "image/png":
                        extension = ".png";
                        break;
                    case "image/gif":
                        extension = ".gif";
                        break;
                }

                if (Upload.Length > 1024*1024) // 1 MB 
                {
                    ModelState.AddModelError("Upload", "Plik jest za du¿y (max. 1 MB)");
                    return Page();
                }

                var fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + extension;
                var path = Path.Combine(imagesDir, fileName);

                using var uploadStream = Upload.OpenReadStream();
                using var image = new MagickImage(uploadStream);
                watermark.Evaluate(Channels.Alpha, EvaluateOperator.Divide, 4);
                image.Composite(watermark, Gravity.Southeast, CompositeOperator.Over);

                await image.WriteAsync(path);

            }
            return RedirectToPage("Index");
        }
    }
}
