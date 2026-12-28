namespace porfolio_mongo_db.Areas.Home.Services
{
    public static class ImageHelper
    {
        // New images arrive as data URLs; images that are already saved keep their url.
        public static string SaveIfDataUrl(string url, string folder)
        {
            return url.StartsWith("data:")
                ? SaveBase64Image(url, Path.Combine("static", folder), $"{Guid.NewGuid():N}.png")
                : url;
        }

        public static string SaveBase64Image(string base64Image, string folderPath, string fileName)
        {
            try
            {
                if (base64Image.Contains(","))
                {
                    base64Image = base64Image.Split(',')[1];
                }

                byte[] imageBytes = Convert.FromBase64String(base64Image);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string filePath = Path.Combine(folderPath, fileName);
                File.WriteAllBytes(filePath, imageBytes);
                return '/' + filePath.Replace('\\', '/');
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving image: " + ex.Message);
            }
        }
    }
}
