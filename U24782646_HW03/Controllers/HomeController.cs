using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u24782646_HW03.Models;
using u24782646_HW03.ViewModels;
using OfficeOpenXml;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace u24782646_HW03.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoresContext db = new BikeStoresContext();

        
        public ActionResult Index()
        {
            ViewBag.ProductCount = db.Products.Count();
            ViewBag.CustomerCount = db.Customers.Count();
            ViewBag.StaffCount = db.Staffs.Count();
            return View();
        }

        
        public ActionResult BrandReport()
        {
            var data = db.Products
                .GroupBy(p => p.Brand.BrandName)
                .Select(g => new BrandReportVm
                {
                    Brand = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            return View(data);
        }

        
        public ActionResult CategoryReport()
        {
            var data = db.Products
                .GroupBy(p => p.Category.CategoryName)
                .Select(g => new CategoryReportVm
                {
                    Category = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            return View(data);
        }

       
        public ActionResult Maintain()
        {
            ViewBag.StaffList = db.Staffs
                .Select(s => new { s.StaffId, FullName = s.FirstName + " " + s.LastName })
                .ToList();

            ViewBag.CustomerList = db.Customers
                .Select(c => new { c.CustomerId, FullName = c.FirstName + " " + c.LastName })
                .ToList();

            ViewBag.ProductList = db.Products
                .Select(p => new { p.ProductId, p.ProductName })
                .ToList();

            return View();
        }

        
        public JsonResult GetAllStaff()
        {
            var list = db.Staffs
                .OrderBy(x => x.StaffId)
                .Select(x => new
                {
                    x.StaffId,
                    x.FirstName,
                    x.LastName,
                    x.Email,
                    x.Phone,
                    x.StoreId,
                    x.ManagerId
                }).ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllCustomers()
        {
            var list = db.Customers
                .OrderBy(x => x.CustomerId)
                .Select(x => new
                {
                    x.CustomerId,
                    x.FirstName,
                    x.LastName,
                    x.Email,
                    x.Phone,
                    x.City,
                    x.State
                }).ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllProducts()
        {
            var list = db.Products
                .OrderBy(x => x.ProductId)
                .Select(x => new
                {
                    x.ProductId,
                    x.ProductName,
                    x.ModelYear,
                    x.ListPrice,
                    BrandName = x.Brand.BrandName 
                })
                .ToList();

            return Json(list, JsonRequestBehavior.AllowGet);
        }
        

        [HttpPost]
        public ActionResult SaveReport(string reportName, string reportType, string reportSource, string chartImage)
        {
            if (string.IsNullOrWhiteSpace(reportName))
                reportName = "Report_" + DateTime.Now.ToString("yyyyMMdd_HHmm");

            string folder = Server.MapPath("~/App_Data/Reports/");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, $"{reportName}.{reportType.ToLower()}");

            
            IEnumerable<dynamic> data;
            string title;
            if (reportSource == "category")
            {
                data = db.Products
                    .GroupBy(p => p.Category.CategoryName)
                    .Select(g => new { Label = g.Key, Count = g.Count() })
                    .ToList();
                title = "Products per Category";
            }
            else
            {
                data = db.Products
                    .GroupBy(p => p.Brand.BrandName)
                    .Select(g => new { Label = g.Key, Count = g.Count() })
                    .ToList();
                title = "Products per Brand";
            }

            
            switch (reportType.ToLower())
            {
                case "pdf":
                    ExportPdf(data, filePath, title, chartImage);
                    break;
                case "xlsx":
                    ExportExcel(data, filePath, title);
                    break;
                case "csv":
                    System.IO.File.WriteAllLines(filePath, data.Select(x => $"{x.Label},{x.Count}"));
                    break;
            }

            TempData["Message"] = $"Report saved: {reportName}.{reportType}";
            return RedirectToAction(reportSource == "category" ? "CategoryReport" : "BrandReport");
        }

        
        private void ExportPdf(IEnumerable<dynamic> data, string filePath, string title, string chartImageBase64 = null)
        {
            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                var doc = new Document(PageSize.A4);
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                doc.Add(new Paragraph(title, titleFont));
                doc.Add(new Paragraph("\n"));

                
                if (!string.IsNullOrEmpty(chartImageBase64))
                {
                    try
                    {
                        var base64Data = chartImageBase64.Split(',')[1];
                        byte[] bytes = Convert.FromBase64String(base64Data);
                        iTextSharp.text.Image chartImg = iTextSharp.text.Image.GetInstance(bytes);
                        chartImg.ScaleToFit(450f, 250f);
                        chartImg.Alignment = Element.ALIGN_CENTER;
                        doc.Add(chartImg);
                        doc.Add(new Paragraph("\n"));
                    }
                    catch {}
                }

                
                var table = new PdfPTable(2);
                table.AddCell("Name");
                table.AddCell("Count");
                foreach (var d in data)
                {
                    table.AddCell(d.Label);
                    table.AddCell(d.Count.ToString());
                }
                doc.Add(table);
                doc.Close();
            }
        }

        private void ExportExcel(IEnumerable<dynamic> data, string filePath, string sheetName)
        {
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add(sheetName);
                ws.Cells["A1"].Value = "Name";
                ws.Cells["B1"].Value = "Count";
                int r = 2;
                foreach (var d in data)
                {
                    ws.Cells[r, 1].Value = d.Label;
                    ws.Cells[r, 2].Value = d.Count;
                    r++;
                }
                package.SaveAs(new FileInfo(filePath));
            }
        }

        
        public ActionResult ArchiveList()
        {
            string folder = Server.MapPath("~/App_Data/Reports/");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            var files = Directory.GetFiles(folder)
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.CreationTime)
                .ToList();

            return PartialView("_ReportArchive", files);
        }

        public FileResult DownloadFile(string name)
        {
            string path = Server.MapPath("~/App_Data/Reports/" + name);
            string mime = "application/octet-stream";
            return File(path, mime, name);
        }

        public ActionResult DeleteFile(string name, string reportSource)
        {
            string path = Server.MapPath("~/App_Data/Reports/" + name);
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);

            return RedirectToAction(reportSource == "category" ? "CategoryReport" : "BrandReport");
        }
    }
}