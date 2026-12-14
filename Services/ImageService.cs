namespace NoteManager.Services
{
    public class ImageService
    {
        private readonly string _uploadsPath;

        private const long MaxFileSize = 2 * 1024 * 1024;

        private static readonly Dictionary<string, byte[]> FileSignatures = new()
        {
            { ".jpg", new byte[] { 0xFF, 0xD8, 0xFF } },
            { ".png", new byte[]
                { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } }
        };

        public ImageService(IWebHostEnvironment environment)
        {
            _uploadsPath = Path.Combine(
                environment.WebRootPath, "uploads");

            Directory.CreateDirectory(_uploadsPath);
        }

        public string? ValidateImage(IFormFile file)
        {
            if (file.Length == 0)
            {
                return "The selected image is empty.";
            }

            if (file.Length >= MaxFileSize)
            {
                return "Image must be smaller than 2 MB.";
            }

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!FileSignatures.TryGetValue(extension, out var signature))
            {
                return "Only JPG and PNG images are allowed.";
            }

            using var stream = file.OpenReadStream();
            using var reader = new BinaryReader(stream);

            byte[] header = reader.ReadBytes(signature.Length);

            if (!header.SequenceEqual(signature))
            {
                return "The file content does not match the image format.";
            }

            return null;
        }

        public async Task<string> SaveImageAsync(IFormFile file)
        {
            string? validationError = ValidateImage(file);

            if (validationError != null)
            {
                throw new ArgumentException(validationError);
            }

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            string fileName = $"{Guid.NewGuid()}{extension}";

            string filePath = Path.Combine(_uploadsPath, fileName);

            using var stream = new FileStream(
                filePath, FileMode.CreateNew);

            await file.CopyToAsync(stream);

            return fileName;
        }

        public void DeleteImage(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            if (fileName != Path.GetFileName(fileName))
            {
                return;
            }

            string extension = Path.GetExtension(fileName)
                .ToLowerInvariant();

            if (!FileSignatures.ContainsKey(extension) ||
                !Guid.TryParse(Path.GetFileNameWithoutExtension(fileName), out _))
            {
                return;
            }

            string filePath = Path.Combine(_uploadsPath, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}