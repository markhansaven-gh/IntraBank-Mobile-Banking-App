namespace IntraBank.Services.Validation.ProfilePic
{
    public class ProfilePicValidationService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly string[] _allowedImageFileExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp",
            ".gif"
        };

        public ProfilePicValidationService(
            IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public ProfilePicValidationResult ValidateProfilePic(
            string incomingImageURL)
        {
            if (String.IsNullOrWhiteSpace(incomingImageURL))
            {
                return ProfilePicValidationResult.Invalid(
                    "PROFILE_PIC_URL_REQUIRED",
                    "A profile picture URL is required.");
            }

            string imageURL = incomingImageURL.Trim();

            if (imageURL.Contains('?') || imageURL.Contains('#'))
            {
                return ProfilePicValidationResult.Invalid(
                    "PROFILE_PIC_URL_INVALID",
                    "The profile picture URL cannot contain a query string or fragment.");
            }

            string fileName             = Path.GetFileName(imageURL);
            string requiredImageURL     = $"/profile-images/{fileName}";

            if (String.IsNullOrWhiteSpace(fileName) ||
                String.Equals(imageURL, requiredImageURL,
                    StringComparison.Ordinal) == false)
            {
                return ProfilePicValidationResult.Invalid(
                    "PROFILE_PIC_URL_INVALID",
                    "The profile picture URL must point directly to a file in /profile-images.");
            }

            string imageFileExtension           = Path.GetExtension(fileName);
            bool imageFileExtensionIsAllowed    =
                _allowedImageFileExtensions.Contains(
                    imageFileExtension,
                    StringComparer.OrdinalIgnoreCase);

            if (imageFileExtensionIsAllowed == false)
            {
                return ProfilePicValidationResult.Invalid(
                    "PROFILE_PIC_FILE_TYPE_INVALID",
                    "The profile picture must be a JPG, JPEG, PNG, WEBP, or GIF image.");
            }

            string webRootPath = _webHostEnvironment.WebRootPath;

            if (String.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(
                    _webHostEnvironment.ContentRootPath,
                    "wwwroot");
            }

            string profileImagesDirectoryPath = Path.GetFullPath(
                Path.Combine(webRootPath, "profile-images"));

            string imageFilePath = Path.GetFullPath(
                Path.Combine(profileImagesDirectoryPath, fileName));

            string requiredDirectoryPrefix =
                profileImagesDirectoryPath + Path.DirectorySeparatorChar;

            bool fileIsInsideProfileImagesDirectory =
                imageFilePath.StartsWith(
                    requiredDirectoryPrefix,
                    StringComparison.Ordinal);

            if (fileIsInsideProfileImagesDirectory == false)
            {
                return ProfilePicValidationResult.Invalid(
                    "PROFILE_PIC_URL_INVALID",
                    "The profile picture URL points outside /profile-images.");
            }

            if (File.Exists(imageFilePath) == false)
            {
                return ProfilePicValidationResult.Invalid(
                    "PROFILE_PIC_NOT_FOUND",
                    $"The profile picture file does not exist at: {imageURL}");
            }

            return ProfilePicValidationResult.Valid();
        }
    }

    public class ProfilePicValidationResult
    {
        public bool IsValid { get; private set; }

        public string ErrorCode { get; private set; } = String.Empty;

        public string ErrorMessage { get; private set; } = String.Empty;

        public static ProfilePicValidationResult Valid()
        {
            return new ProfilePicValidationResult()
            {
                IsValid = true
            };
        }

        public static ProfilePicValidationResult Invalid(
            string errorCode,
            string errorMessage)
        {
            return new ProfilePicValidationResult()
            {
                IsValid = false,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };
        }
    }
}
