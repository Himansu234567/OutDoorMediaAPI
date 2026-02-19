//using iText.Kernel.Pdf;
//using iText.Kernel.Pdf.Canvas.Parser;
//using iText.Kernel.Pdf.Canvas.Parser.Listener;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Configuration;
//using System.Reflection.PortableExecutable;
//using System.Text;

//public class CommonFileUploadService
//{
//    private readonly IConfiguration _configuration;

//    public CommonFileUploadService(IConfiguration configuration)
//    {
//        _configuration = configuration;
//    }

//    public async Task<(bool Status, string Message, List<string> UploadedFiles, byte[] ClipBytes)>
//        UploadLikeNewsClipAsync(List<IFormFile> files, string folderName)
//    {
//        List<string> uploadedFiles = new List<string>();
//        byte[] lastFileBytes = null;

//        if (files == null || files.Count == 0)
//        {
//            return (true, "No files", uploadedFiles, null);
//        }

//        try
//        {
//            string uploadRootPath = _configuration["UploadImagePathUrl"];
//            string dateFolder = DateTime.Now.ToString("dd-MM-yyyy");
//            string finalFolderPath = Path.Combine(uploadRootPath, folderName, dateFolder);

//            if (!Directory.Exists(finalFolderPath))
//            {
//                Directory.CreateDirectory(finalFolderPath);
//            }

//            foreach (var file in files)
//            {
//                if (file == null || file.Length == 0)
//                    continue;

//                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf", ".docx" };
//                var fileExtension = Path.GetExtension(file.FileName).ToLower();

//                if (!allowedExtensions.Contains(fileExtension))
//                {
//                    return (false, "Invalid file type. Only jpg, jpeg, png, pdf, docx are allowed.", null, null);
//                }

//                #region Check For Malicious                     
//                if (fileExtension == ".pdf")
//                {
//                    using (var ms = new MemoryStream())
//                    {
//                        await file.CopyToAsync(ms);
//                        ms.Position = 0;
//                        using (var pdfReader = new PdfReader(ms))
//                        using (var pdfDoc = new PdfDocument(pdfReader))
//                        {
//                            string fullText = "";
//                            for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
//                            {
//                                var strategy = new SimpleTextExtractionStrategy();
//                                string pageText = PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i), strategy);
//                                fullText += pageText + "\n";
//                            }

//                            string lowerText = fullText.ToLower();
//                            string[] dangerousKeywords = new[]
//                            {
//                                "document.cookie","base64","data:image","pdf","迅捷PDF编辑器","malware","exploit",
//                                "script","eval(","javascript:","onerror","onload","onclick","onmouseover",
//                                "settimeout(","setinterval(","document.write","window.location","alert(","prompt(",
//                                "confirm(","fetch(","xmlhttprequest",
//                                "select ","insert ","update ","delete ","drop ","create ","alter ","truncate ","union ",
//                                "<?php","require","include","require_once","include_once",
//                                "import ","from ","def ","class ","exec(","__import__","os.system","subprocess",
//                                "#!/bin/bash","#!/bin/sh","chmod ","chown ","rm -","curl ","wget ","nc ","bash -i",
//                                "powershell","invoke-expression","invoke-webrequest","new-object","iex ",
//                                "<iframe","<object","<embed","<applet","data:text/html","vbscript:"
//                            };

//                            if (dangerousKeywords.Any(k => lowerText.Contains(k)))
//                            {
//                                return (false, "PDF contains potentially malicious content.", null, null);
//                            }
//                        }
//                    }
//                }
//                #endregion

//                var uniqueFileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileNameWithoutExtension(file.FileName)}{Path.GetExtension(file.FileName)}";

//                string filePath = $"~/Uploads/{folderName}/{dateFolder}/{uniqueFileName}";
//                string filePathSave = Path.Combine(finalFolderPath, uniqueFileName);

//                using (var stream = new FileStream(filePathSave, FileMode.Create))
//                {
//                    await file.CopyToAsync(stream);
//                }

//                using (var ms = new MemoryStream())
//                {
//                    using (var uploadStream = file.OpenReadStream())
//                    {
//                        await uploadStream.CopyToAsync(ms);
//                    }
//                    lastFileBytes = ms.ToArray();
//                }

//                uploadedFiles.Add(filePath);
//            }

//            return (true, "Success", uploadedFiles, lastFileBytes);
//        }
//        catch (Exception ex)
//        {
//            return (false, ex.Message, null, null);
//        }
//    }
//}






using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Text;

public class CommonFileUploadService
{
    private readonly IWebHostEnvironment _env;

    public CommonFileUploadService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<(bool Status, string Message, List<string> UploadedFiles, byte[] ClipBytes)>
        UploadLikeNewsClipAsync(List<IFormFile> files, string folderName)
    {
        List<string> uploadedFiles = new List<string>();
        byte[] lastFileBytes = null;

        if (files == null || files.Count == 0)
            return (true, "No files", uploadedFiles, null);

        try
        {
            string uploadRootPath = Path.Combine(_env.WebRootPath, "Uploads");
            string dateFolder = DateTime.Now.ToString("dd-MM-yyyy");
            string finalFolderPath = Path.Combine(uploadRootPath, folderName, dateFolder);

            if (!Directory.Exists(finalFolderPath))
                Directory.CreateDirectory(finalFolderPath);

            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                    continue;

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf", ".docx" };
                var fileExtension = Path.GetExtension(file.FileName).ToLower();

                if (!allowedExtensions.Contains(fileExtension))
                    return (false, "Invalid file type.", null, null);

                #region PDF Malware Check
                if (fileExtension == ".pdf")
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    ms.Position = 0;

                    using var pdfReader = new PdfReader(ms);
                    using var pdfDoc = new PdfDocument(pdfReader);

                    var sb = new StringBuilder();
                    for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                    {
                        var strategy = new SimpleTextExtractionStrategy();
                        sb.Append(PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i), strategy));
                    }

                    string lowerText = sb.ToString().ToLower();
                    string[] dangerousKeywords = { "script", "javascript", "eval(", "onerror", "onload" };

                    if (dangerousKeywords.Any(k => lowerText.Contains(k)))
                        return (false, "PDF contains malicious content.", null, null);
                }
                #endregion

               

                string ext = Path.GetExtension(file.FileName);
                string uniqueFileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}{ext}";

                


                string filePathSave = Path.Combine(finalFolderPath, uniqueFileName);

                using (var stream = new FileStream(filePathSave, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                using (var ms = new MemoryStream())
                {
                    using var uploadStream = file.OpenReadStream();
                    await uploadStream.CopyToAsync(ms);
                    lastFileBytes = ms.ToArray();
                }

                string publicPath = $"/Uploads/{folderName}/{dateFolder}/{uniqueFileName}";
                uploadedFiles.Add(publicPath);
            }

            return (true, "Success", uploadedFiles, lastFileBytes);
        }
        catch (Exception ex)
        {
            return (false, ex.Message, null, null);
        }
    }
}

