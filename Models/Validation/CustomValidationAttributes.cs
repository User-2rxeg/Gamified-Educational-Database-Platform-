using System.ComponentModel.DataAnnotations;

namespace Gamified_Educational_Database_Platform_.Models.Validation
{
    public class FileValidationAttribute : ValidationAttribute
    {
        private readonly int _maxFileSize;
        private readonly string[] _allowedExtensions;

        public FileValidationAttribute(int maxFileSize = 5 * 1024 * 1024, string[] allowedExtensions = null)
        {
            _maxFileSize = maxFileSize;
            _allowedExtensions = allowedExtensions ?? new[] { ".jpg", ".jpeg", ".png", ".gif" };
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            var file = value as Microsoft.AspNetCore.Http.IFormFile;

            if (file == null)
                return ValidationResult.Success;

            if (file.Length > _maxFileSize)
                return new ValidationResult($"File size cannot exceed {_maxFileSize / 1024 / 1024} MB");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                return new ValidationResult($"Only {string.Join(", ", _allowedExtensions)} files are allowed");

            return ValidationResult.Success;
        }
    }
}
