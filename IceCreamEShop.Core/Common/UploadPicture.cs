namespace IceCreamEShop.Core.Common
{
    public static class UploadPicture
    {
        public async static Task<string> GetUrlAsync(Stream? fileStream, string? fileName, string webRootPath)
        {
            if (fileStream == null)
            {
                return "";
            }

            //使用 Guid 重新命名檔案以避免主機上檔名重複衝突
            string picFileName = Guid.NewGuid().ToString()
                + Path.GetExtension(fileName);

            // 定義產品圖片資料夾路徑
            string path = Path.Combine(webRootPath, "images");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            // 上傳的檔案寫入伺服器硬碟
            using (var newStream = new FileStream(Path.Combine(path, picFileName), FileMode.Create))
            {
                await fileStream.CopyToAsync(newStream);
            }

            return "/images/" + picFileName;
        }
    }
}
