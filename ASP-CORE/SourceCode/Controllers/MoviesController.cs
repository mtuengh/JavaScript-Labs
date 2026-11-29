using MSSV_HoVaTen.Extension;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MSSV_HoVaTen.Data;
using MSSV_HoVaTen.Models;

namespace _31241024317_NguyenHieuMinhTue.Controllers
{
    public class MoviesController : Controller
    {
        // 1. Khai báo biến
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        // 2. Constructor
        public MoviesController(
            ApplicationDbContext context,
            IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 3. Hàm lưu hình ảnh
        private async Task<string?> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }
                .Contains(ext))
                return null;

            var folder = Path.Combine(_env.WebRootPath, "images");

            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;

            var filePath = Path.Combine(folder, fileName);

            using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/" + fileName;
        }

        // 4. GET: Movies
        public async Task<IActionResult> Index()
        {
            var movies = _context.Movies.Include(m => m.GenreObj);

            return View(await movies.ToListAsync());
        }

        // 5. GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // 6. GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name");

            return View();
        }

        // 7. POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                movie.PicturePath =
                    await SaveImageAsync(movie.PictureUpload)
                    ?? "/images/no-image.jpg";

                _context.Add(movie);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.GenreID);

            return View(movie);
        }

        // 8. GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.GenreID);

            return View(movie);
        }

        // 9. POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
                return NotFound();

            if (ModelState.IsValid)
            {
                var existingMovie = await _context.Movies.FindAsync(id);

                if (existingMovie == null)
                    return NotFound();

                existingMovie.Title = movie.Title;
                existingMovie.Summary = movie.Summary;
                existingMovie.ReleaseDate = movie.ReleaseDate;
                existingMovie.Genre = movie.Genre;
                existingMovie.GenreID = movie.GenreID;
                existingMovie.Price = movie.Price;
                existingMovie.Rated = movie.Rated;

                var newPicturePath =
                    await SaveImageAsync(movie.PictureUpload);

                if (newPicturePath != null)
                {
                    existingMovie.PicturePath = newPicturePath;
                }

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.GenreID);

            return View(movie);
        }

        // 10. GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // 11. POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // 12. Kiểm tra Movie tồn tại
       
    // XEM GIỎ HÀNG
    public IActionResult Cart()
    {
        var hoaDon = HttpContext.Session
            .Get<HoaDon>("HoaDon");

        return View("AddToCart", hoaDon);
    }

    // THÊM PHIM VÀO GIỎ HÀNG
    public IActionResult AddToCart(int id)
    {
        var movie = _context.Movies
            .FirstOrDefault(x => x.ID == id);

        if (movie == null)
        {
            return RedirectToAction("Index");
        }

        var hoaDon = HttpContext.Session
            .Get<HoaDon>("HoaDon");

        var chiTiet = hoaDon.ChiTietHoaDons
            .FirstOrDefault(x => x.MaMovie == id);

        if (chiTiet == null)
        {
            chiTiet = new ChiTietHoaDon
            {
                MaMovie = id,
                MovieObj = movie,
                SoLuong = 1
            };

            hoaDon.ChiTietHoaDons.Add(chiTiet);
        }
        else
        {
            chiTiet.SoLuong++;
        }

        hoaDon.TongTien = hoaDon.ChiTietHoaDons
            .Sum(x => x.SoLuong * x.MovieObj.Price);

        HttpContext.Session.Set("HoaDon", hoaDon);

        return View("AddToCart", hoaDon);
    }

    // TĂNG GIẢM SỐ LƯỢNG
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateCart(int id, int change)
    {
        var hoaDon = HttpContext.Session
            .Get<HoaDon>("HoaDon");

        var chiTiet = hoaDon.ChiTietHoaDons
            .FirstOrDefault(x => x.MaMovie == id);

        if (chiTiet != null &&
            (change == 1 || change == -1))
        {
            chiTiet.SoLuong += change;

            if (chiTiet.SoLuong <= 0)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTiet);
            }
        }

        hoaDon.TongTien = hoaDon.ChiTietHoaDons
            .Sum(x => x.SoLuong * x.MovieObj.Price);

        HttpContext.Session.Set("HoaDon", hoaDon);

        return RedirectToAction("Cart");
    }

    // XÓA PHIM KHỎI GIỎ HÀNG
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int maMovies)
    {
        var hoaDon = HttpContext.Session
            .Get<HoaDon>("HoaDon");

        var chiTiet = hoaDon.ChiTietHoaDons
            .FirstOrDefault(x => x.MaMovie == maMovies);

        if (chiTiet != null)
        {
            hoaDon.ChiTietHoaDons.Remove(chiTiet);
        }

        hoaDon.TongTien = hoaDon.ChiTietHoaDons
            .Sum(x => x.SoLuong * x.MovieObj.Price);

        HttpContext.Session.Set("HoaDon", hoaDon);

        return RedirectToAction("Cart");
    }


    [HttpGet]
    public IActionResult Checkout()
    {
        var hoaDon = HttpContext.Session
            .Get<HoaDon>("HoaDon");

        if (hoaDon.ChiTietHoaDons.Count == 0)
        {
            return RedirectToAction("Cart");
        }

        return View(new ShippingDetail
        {
            ReleaseDate = DateTime.Today.AddDays(1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(
        ShippingDetail detail)
    {
        var hoaDon = HttpContext.Session
            .Get<HoaDon>("HoaDon");

        if (hoaDon.ChiTietHoaDons.Count == 0)
        {
            ModelState.AddModelError(
                "", "Giỏ hàng đang trống.");
        }

        if (detail.ReleaseDate.Date < DateTime.Today)
        {
            ModelState.AddModelError(
                "ReleaseDate",
                "Ngày giao không được nhỏ hơn ngày hiện tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(detail);
        }

        var order = new HoaDon
        {
            NgayLap = DateTime.Now,
            TongTien = 0
        };

        var body = new System.Text.StringBuilder();

        body.AppendLine(
            "<h2>MINH TUE CINEMA</h2>");

        body.AppendLine(
            "<p>Cảm ơn bạn đã đặt hàng!</p>");

        body.AppendLine("<hr/><ul>");

        foreach (var ct in hoaDon.ChiTietHoaDons)
        {
            var movie = await _context.Movies
                .FindAsync(ct.MaMovie);

            if (movie == null || ct.SoLuong <= 0)
            {
                ModelState.AddModelError(
                    "", "Sản phẩm không còn hợp lệ.");

                return View(detail);
            }

            order.ChiTietHoaDons.Add(
                new ChiTietHoaDon
                {
                    MaMovie = movie.ID,
                    SoLuong = ct.SoLuong
                });

            var subtotal = movie.Price * ct.SoLuong;

            order.TongTien += subtotal;

            var title = System.Net.WebUtility
                .HtmlEncode(movie.Title);

            body.AppendLine(
                $"<li>{title} - SL: {ct.SoLuong}" +
                $" - {subtotal:N0} đ</li>");
        }

        body.AppendLine("</ul><hr/>");

        body.AppendLine(
            $"<h3>Tổng tiền: {order.TongTien:N0} đ</h3>");

        body.AppendLine(
            "<p>Khách hàng: " +
            System.Net.WebUtility.HtmlEncode(
                detail.Name) + "</p>");

        body.AppendLine(
            "<p>Địa chỉ: " +
            System.Net.WebUtility.HtmlEncode(
                detail.Address) + "</p>");

        body.AppendLine(
            "<p>Số điện thoại: " +
            System.Net.WebUtility.HtmlEncode(
                detail.Mobile) + "</p>");

        _context.HoaDons.Add(order);

        detail.ID = 0;
        _context.ShippingDetails.Add(detail);

        await _context.SaveChangesAsync();

        HttpContext.Session.Remove("HoaDon");

        var config = HttpContext.RequestServices
            .GetRequiredService<IConfiguration>();

        var gmail = config["Email:Address"];
        var password = config["Email:AppPassword"];

        bool emailSent = false;

        if (!string.IsNullOrWhiteSpace(gmail) &&
            !string.IsNullOrWhiteSpace(password))
        {
            emailSent =
                await EmailServiceNew.SendMailGoogleSmtp(
                    gmail,
                    detail.Email,
                    "MINH TUE CINEMA - Xác nhận đơn hàng",
                    body.ToString(),
                    gmail,
                    password);
        }

        ViewBag.OrderId = order.MaHoaDon;
        ViewBag.Total = order.TongTien;
        ViewBag.CustomerName = detail.Name;
        ViewBag.Email = detail.Email;
        ViewBag.EmailSent = emailSent;

        return View("CheckoutCompleted");
    }


        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}
