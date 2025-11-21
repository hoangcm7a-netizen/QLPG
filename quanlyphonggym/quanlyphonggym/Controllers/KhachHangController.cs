using quanlyphonggym.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace quanlyphonggym.Controllers
{
    public class KhachHangController : Controller
    {
        private GymDbContext db = new GymDbContext();

        // Kiểm tra đăng nhập
        private bool IsLoggedIn()
        {
            return Session["User"] != null;
        }

        // GET: KhachHang
        [HttpGet]
        public ActionResult Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            // Lấy danh sách khách hàng từ CSDL
            var danhSach = db.Khachhangs.ToList();
            return View(danhSach);
        }

        // GET: KhachHang/Create
        [HttpGet]
        public ActionResult Create()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            var model = new Khachhang
            {
                TrangThai = "Đang hoạt động" // hoặc giá trị mặc định bạn muốn
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Khachhang kh, string CapturedImages)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                try
                {
                    db.Khachhangs.Add(kh);
                    db.SaveChanges();

                    // ✅ Lưu theo Id
                    string rootPath = Server.MapPath("~/Content/Scripts/data/");
                    string customerFolder = Path.Combine(rootPath, kh.Id.ToString());

                    if (!Directory.Exists(customerFolder))
                        Directory.CreateDirectory(customerFolder);

                    if (!string.IsNullOrEmpty(CapturedImages))
                    {
                        var images = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(CapturedImages);
                        int index = 1;
                        foreach (var base64 in images)
                        {
                            var parts = base64.Split(',');
                            var meta = parts[0];
                            var bytes = Convert.FromBase64String(parts[1]);

                            string extension = ".jpg";
                            if (meta.Contains("image/png")) extension = ".png";
                            else if (meta.Contains("image/jpeg")) extension = ".jpeg";

                            string filePath = Path.Combine(customerFolder, $"{index}{extension}");
                            System.IO.File.WriteAllBytes(filePath, bytes);
                            index++;
                        }
                    }

                    TempData["SuccessMessage"] = "Tạo khách hàng mới thành công và đã lưu ảnh!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi lưu dữ liệu: " + ex.Message);
                }
            }
            return View(kh);
        }


        // GET: KhachHang/Edit/1
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var khachHang = db.Khachhangs.Find(id);
            if (khachHang == null)
            {
                return HttpNotFound();
            }

            return View(khachHang);
        }

        // Chỉnh sửa - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Khachhang kh, string CapturedImages)
        {
            if (ModelState.IsValid)
            {
                // 1. Tìm khách hàng cũ trong database
                var existingKh = db.Khachhangs.Find(kh.Id);
                if (existingKh == null) return HttpNotFound();

                // 2. Cập nhật các thông tin cơ bản
                existingKh.Ten = kh.Ten;
                existingKh.DienThoai = kh.DienThoai;
                existingKh.DichVu = kh.DichVu;
                existingKh.NgayBatDau = kh.NgayBatDau;
                existingKh.NgayHetHan = kh.NgayHetHan;

                // Tự động cập nhật trạng thái dựa trên ngày hết hạn
                if (existingKh.NgayHetHan >= DateTime.Now)
                {
                    existingKh.TrangThai = "Đang hoạt động";
                }
                else
                {
                    existingKh.TrangThai = "Không hoạt động";
                }

                // 3. Xử lý ảnh (Chỉ thực hiện nếu người dùng có chụp lại ảnh mới)
                if (!string.IsNullOrEmpty(CapturedImages))
                {
                    try
                    {
                        // Đường dẫn thư mục ảnh của khách hàng này
                        string rootPath = Server.MapPath("~/Content/Scripts/data/");
                        string customerFolder = Path.Combine(rootPath, kh.Id.ToString());

                        // Nếu thư mục chưa có thì tạo, có rồi thì xóa sạch ảnh cũ đi
                        if (!Directory.Exists(customerFolder))
                        {
                            Directory.CreateDirectory(customerFolder);
                        }
                        else
                        {
                            // Xóa ảnh cũ để lưu ảnh mới
                            System.IO.DirectoryInfo di = new DirectoryInfo(customerFolder);
                            foreach (FileInfo file in di.GetFiles())
                            {
                                file.Delete();
                            }
                        }

                        // Lưu ảnh mới (Logic giống hệt bên Create)
                        var images = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(CapturedImages);
                        int index = 1;
                        foreach (var base64 in images)
                        {
                            var parts = base64.Split(',');
                            var meta = parts[0];
                            var bytes = Convert.FromBase64String(parts[1]);

                            string extension = ".jpg";
                            if (meta.Contains("image/png")) extension = ".png";

                            string filePath = Path.Combine(customerFolder, $"{index}{extension}");
                            System.IO.File.WriteAllBytes(filePath, bytes);
                            index++;
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Lỗi khi lưu ảnh mới: " + ex.Message);
                        return View(kh);
                    }
                }

                // 4. Lưu thay đổi vào Database
                db.SaveChanges();

                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Index");
            }
            return View(kh);
        }

        // GET: KhachHang/Delete/1
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var kh = db.Khachhangs.Find(id);
            if (kh == null) return HttpNotFound();

            return View(kh);
        }

        // Xóa - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var kh = db.Khachhangs.Find(id);
            if (kh != null)
            {
                db.Khachhangs.Remove(kh);
                db.SaveChanges();

                // Xóa ảnh nếu có
                string folder = Server.MapPath("~/Content/Scripts/data/");
                var files = Directory.GetFiles(folder, id + ".*"); // tìm mọi extension
                foreach (var file in files) System.IO.File.Delete(file);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public JsonResult TimTheoTen(string ten)
        {
            // 1. Tìm khách hàng theo tên
            var kh = db.Khachhangs.FirstOrDefault(x => x.Ten == ten);

            // 2. Kiểm tra: Phải tìm thấy khách hàng VÀ Ngày hết hạn phải lớn hơn hoặc bằng hôm nay
            if (kh != null && kh.NgayHetHan >= DateTime.Now)
            {
                return Json(new
                {
                    success = true,
                    ten = kh.Ten,
                    sdt = kh.DienThoai,
                    goiTap = kh.DichVu,
                    ngayBatDau = kh.NgayBatDau?.ToString("dd/MM/yyyy"),
                    ngayHetHan = kh.NgayHetHan?.ToString("dd/MM/yyyy"),
                    conLai = (kh.NgayHetHan.Value - DateTime.Now).Days, // Tính số ngày còn lại thực tế
                    trangThai = kh.NgayHetHan >= DateTime.Now ? "Đang hoạt động" : "Không hoạt động",
                    ghiChu = "Điểm danh thành công ✅"
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                // Trường hợp: Không tìm thấy tên HOẶC Thẻ đã hết hạn -> Trả về "Người lạ"
                return Json(new { success = false, message = "Người lạ" }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        public JsonResult DiemDanh(string ten)
        {
            var kh = db.Khachhangs.FirstOrDefault(x => x.Ten == ten);

            if (kh != null)
            {
                if (kh.ConLai > 0) // còn ngày sử dụng
                {
                    return Json(new
                    {
                        success = true,
                        message = "Mở cửa",
                        ten = kh.Ten,
                        sdt = kh.DienThoai,
                        goiTap = kh.DichVu,
                        ngayBatDau = kh.NgayBatDau?.ToString("dd/MM/yyyy"),
                        ngayHetHan = kh.NgayHetHan?.ToString("dd/MM/yyyy"),
                        conLai = kh.ConLai
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, message = "Thẻ đã hết hạn" }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new { success = false, message = "Người lạ" }, JsonRequestBehavior.AllowGet);
        }



        [HttpGet]
        public JsonResult GetCustomerImages(int id)
        {
            string folder = Server.MapPath("~/Content/Scripts/data/" + id);
            if (!Directory.Exists(folder))
                return Json(new string[] { }, JsonRequestBehavior.AllowGet);

            var files = Directory.GetFiles(folder)
                .Select(f => "/Content/Scripts/data/" + id + "/" + Path.GetFileName(f))
                .ToList();

            return Json(files, JsonRequestBehavior.AllowGet);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
