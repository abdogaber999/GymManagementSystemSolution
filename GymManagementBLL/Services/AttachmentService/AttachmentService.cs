using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.AttachmentService
{    
    public class AttachmentService : IAttachmentService
    {
        public AttachmentService(IHostEnvironment hostEnvironment) 
        {
            _hostEnvironment = hostEnvironment;
        }

        private readonly string[] allowedExtensions = {".jpg", ".jpeg", ".png"};
        private readonly long maxFileSize = 5 * 1024 * 1024; //5MB 
        private readonly IHostEnvironment _hostEnvironment;

        public string? Upload(string folderName, IFormFile file)
        {
            try
            {
                if (folderName == null || file == null || file.Length == 0) return null;

                if (file.Length > maxFileSize) return null;

                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(extension)) return null;

                var folderpath = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot", "images", folderName);
                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }

                var filename = Guid.NewGuid().ToString() + extension;

                var filepath = Path.Combine(folderpath, filename);

                using var filestream = new FileStream(filepath, FileMode.Create);
                file.CopyTo(filestream);

                return filename;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Failed To Upload File To Folder = {folderName} : {ex}");
                return null;
            }
        }


        public bool Delete(string filename, string folderName)
        {
            try
            {
                if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(folderName))
                    return false;

                var FullPath = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot", "images", folderName, filename);
                if (File.Exists(FullPath))
                {
                    File.Delete(FullPath);
                    return true;
                }
                return false;
            }
            catch( Exception ex )
            {
                Console.WriteLine($"Failed To Delete File With Name {filename} :{ex}");
                return false;
            }
        }


    }
}
