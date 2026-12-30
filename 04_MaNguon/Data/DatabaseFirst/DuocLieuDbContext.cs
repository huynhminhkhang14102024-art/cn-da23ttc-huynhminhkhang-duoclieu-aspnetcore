using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using DuocLieuMVC.Models.DatabaseFirst;

namespace DuocLieuMVC.Data.DatabaseFirst;

// === NGỮ CẢNH CƠ SỞ DỮ LIỆU NGHIỆP VỤ (DATABASE FIRST) ===
// Lớp DuocLieuDbContext ánh xạ toàn bộ các bảng, chỉ mục và khóa ngoại từ cơ sở dữ liệu SQL Server hiện có.
public partial class DuocLieuDbContext : DbContext
{
    // === HÀM KHỞI TẠO ===
    // Nhận tùy chọn cấu hình DbContextOptions cho SQL Server và truyền lên lớp cha DbContext.
    public DuocLieuDbContext(DbContextOptions<DuocLieuDbContext> options)
        : base(options)
    {
    }

    // === KHAI BÁO CÁC TẬP THỰC THỂ (DBSET) ===
    // Bảng lưu danh sách hình ảnh của từng cây dược liệu.
    public virtual DbSet<AnhCay> AnhCays { get; set; }

    // Bảng lưu thông tin các bài thuốc cổ truyền và hiện đại.
    public virtual DbSet<BaiThuoc> BaiThuocs { get; set; }

    // Bảng trung gian liên kết nhiều-nhiều giữa bài thuốc và bệnh điều trị.
    public virtual DbSet<BaiThuocBenh> BaiThuocBenhs { get; set; }

    // Bảng trung gian liên kết nhiều-nhiều giữa bài thuốc và tác dụng phụ.
    public virtual DbSet<BaiThuocTacDungPhu> BaiThuocTacDungPhus { get; set; }

    // Bảng danh mục các loại bệnh và triệu chứng.
    public virtual DbSet<Benh> Benhs { get; set; }

    // Bảng chính lưu thông tin chi tiết các cây dược liệu.
    public virtual DbSet<CayDuocLieu> CayDuocLieus { get; set; }

    // Bảng trung gian liên kết cây dược liệu với các vùng trồng tương ứng.
    public virtual DbSet<CayVungTrong> CayVungTrongs { get; set; }

    // Bảng lưu công dụng chữa bệnh cụ thể của từng cây dược liệu.
    public virtual DbSet<CongDungCay> CongDungCays { get; set; }

    // Bảng danh mục phân loại nhóm cây dược liệu.
    public virtual DbSet<NhomCay> NhomCays { get; set; }

    // Bảng lưu quy trình canh tác, chăm sóc và thu hái cây dược liệu.
    public virtual DbSet<QuyTrinhCanhTac> QuyTrinhCanhTacs { get; set; }

    // Bảng danh mục các tác dụng phụ có thể gặp phải.
    public virtual DbSet<TacDungPhu> TacDungPhus { get; set; }

    // Bảng lưu tài khoản người dùng trong lược đồ SQL Server gốc.
    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    // Bảng lưu chi tiết thành phần cây dược liệu cấu thành nên mỗi bài thuốc.
    public virtual DbSet<ThanhPhanBaiThuoc> ThanhPhanBaiThuocs { get; set; }

    // Bảng danh mục vai trò người dùng trong lược đồ SQL Server gốc.
    public virtual DbSet<VaiTro> VaiTros { get; set; }

    // Bảng lưu thông tin vùng trồng dược liệu và số liệu kinh tế.
    public virtual DbSet<VungTrong> VungTrongs { get; set; }

    // === CẤU HÌNH ÁNH XẠ MÔ HÌNH DỮ LIỆU (FLUENT API) ===
    // Định nghĩa chi tiết khóa chính, chỉ mục, độ dài cột, giá trị mặc định và quan hệ khóa ngoại của từng bảng.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Thiết lập bảng mã sắp xếp tiếng Việt không phân biệt hoa thường, phân biệt dấu.
        modelBuilder.UseCollation("Vietnamese_100_CI_AS");

        // === CẤU HÌNH BẢNG ANHCAY ===
        modelBuilder.Entity<AnhCay>(entity =>
        {
            // Khóa chính là cột MaAnh.
            entity.HasKey(e => e.MaAnh);

            // Ánh xạ tới bảng AnhCay trong SQL Server.
            entity.ToTable("AnhCay");

            // Chỉ mục duy nhất đảm bảo một cây không có hai đường dẫn ảnh trùng nhau.
            entity.HasIndex(e => new { e.MaCay, e.DuongDan }, "UQ_AnhCay_MaCay_DuongDan").IsUnique();

            // Chỉ mục lọc duy nhất đảm bảo mỗi cây chỉ có tối đa một ảnh đại diện (LaAnhDaiDien = 1).
            entity.HasIndex(e => e.MaCay, "UX_AnhCay_AnhDaiDien")
                .IsUnique()
                .HasFilter("([LaAnhDaiDien]=(1))");

            // Giới hạn độ dài tối đa của đường dẫn ảnh và mô tả ảnh.
            entity.Property(e => e.DuongDan).HasMaxLength(400);
            entity.Property(e => e.MoTaAnh).HasMaxLength(255);

            // Chỉ ảnh đại diện có MaCay duy nhất nhờ filtered index; mỗi cây vẫn có thể có nhiều ảnh.
            entity.HasOne(d => d.MaCayNavigation).WithMany(p => p.AnhCays)
                .HasForeignKey(d => d.MaCay)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AnhCay_CayDuocLieu");
        });

        // === CẤU HÌNH BẢNG BAITHUOC ===
        modelBuilder.Entity<BaiThuoc>(entity =>
        {
            // Khóa chính là cột MaBaiThuoc.
            entity.HasKey(e => e.MaBaiThuoc);

            // Ánh xạ tới bảng BaiThuoc trong SQL Server.
            entity.ToTable("BaiThuoc");

            // Chỉ mục thường hỗ trợ tìm kiếm nhanh theo tên bài thuốc.
            entity.HasIndex(e => e.TenBaiThuoc, "IX_BaiThuoc_TenBaiThuoc");

            // Ràng buộc duy nhất tránh trùng lặp tên bài thuốc.
            entity.HasIndex(e => e.TenBaiThuoc, "UQ_BaiThuoc_TenBaiThuoc").IsUnique();

            // Giới hạn độ dài tối đa cho liều lượng dùng, nguồn tham khảo và tên bài thuốc.
            entity.Property(e => e.LieuLuongDung).HasMaxLength(150);
            entity.Property(e => e.NguonThamKhao).HasMaxLength(500);
            entity.Property(e => e.TenBaiThuoc).HasMaxLength(200);
        });

        // === CẤU HÌNH BẢNG BAITHUOCBENH ===
        modelBuilder.Entity<BaiThuocBenh>(entity =>
        {
            // Khóa chính phức hợp gồm cặp (MaBaiThuoc, MaBenh).
            entity.HasKey(e => new { e.MaBaiThuoc, e.MaBenh });

            // Ánh xạ tới bảng BaiThuocBenh trong SQL Server.
            entity.ToTable("BaiThuocBenh");

            // Chỉ mục tăng tốc truy vấn danh sách bài thuốc theo mã bệnh.
            entity.HasIndex(e => e.MaBenh, "IX_BaiThuocBenh_MaBenh");

            // Giới hạn độ dài cột ghi chú tối đa 500 ký tự.
            entity.Property(e => e.GhiChu).HasMaxLength(500);

            // Khóa ngoại liên kết tới bảng BaiThuoc.
            entity.HasOne(d => d.MaBaiThuocNavigation).WithMany(p => p.BaiThuocBenhs)
                .HasForeignKey(d => d.MaBaiThuoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BaiThuocBenh_BaiThuoc");

            // Khóa ngoại liên kết tới bảng Benh.
            entity.HasOne(d => d.MaBenhNavigation).WithMany(p => p.BaiThuocBenhs)
                .HasForeignKey(d => d.MaBenh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BaiThuocBenh_Benh");
        });

        // === CẤU HÌNH BẢNG BAITHUOCTACDUNGPHU ===
        modelBuilder.Entity<BaiThuocTacDungPhu>(entity =>
        {
            // Khóa chính phức hợp gồm cặp (MaBaiThuoc, MaTDP).
            entity.HasKey(e => new { e.MaBaiThuoc, e.MaTDP });

            // Ánh xạ tới bảng BaiThuocTacDungPhu trong SQL Server.
            entity.ToTable("BaiThuocTacDungPhu");

            // Chỉ mục tăng tốc truy vấn theo mã tác dụng phụ.
            entity.HasIndex(e => e.MaTDP, "IX_BaiThuocTacDungPhu_MaTDP");

            // Giới hạn độ dài cột lưu ý tối đa 500 ký tự.
            entity.Property(e => e.LuuY).HasMaxLength(500);

            // Khóa ngoại liên kết tới bảng BaiThuoc.
            entity.HasOne(d => d.MaBaiThuocNavigation).WithMany(p => p.BaiThuocTacDungPhus)
                .HasForeignKey(d => d.MaBaiThuoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BaiThuocTacDungPhu_BaiThuoc");

            // Khóa ngoại liên kết tới bảng TacDungPhu.
            entity.HasOne(d => d.MaTDPNavigation).WithMany(p => p.BaiThuocTacDungPhus)
                .HasForeignKey(d => d.MaTDP)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BaiThuocTacDungPhu_TacDungPhu");
        });

        // === CẤU HÌNH BẢNG BENH ===
        modelBuilder.Entity<Benh>(entity =>
        {
            // Khóa chính là cột MaBenh.
            entity.HasKey(e => e.MaBenh);

            // Ánh xạ tới bảng Benh trong SQL Server.
            entity.ToTable("Benh");

            // Ràng buộc duy nhất đảm bảo tên bệnh không bị trùng lặp.
            entity.HasIndex(e => e.TenBenh, "UQ_Benh_TenBenh").IsUnique();

            // Giới hạn độ dài tối đa của tên bệnh là 150 ký tự.
            entity.Property(e => e.TenBenh).HasMaxLength(150);
        });

        // === CẤU HÌNH BẢNG CAYDUOCLIEU ===
        modelBuilder.Entity<CayDuocLieu>(entity =>
        {
            // Khóa chính là cột MaCay.
            entity.HasKey(e => e.MaCay);

            // Ánh xạ tới bảng CayDuocLieu trong SQL Server.
            entity.ToTable("CayDuocLieu");

            // Chỉ mục hỗ trợ lọc nhanh cây dược liệu theo nhóm cây.
            entity.HasIndex(e => e.MaNhom, "IX_CayDuocLieu_MaNhom");

            // Chỉ mục hỗ trợ tìm kiếm nhanh theo tên cây.
            entity.HasIndex(e => e.TenCay, "IX_CayDuocLieu_TenCay");

            // Chỉ mục lọc duy nhất cho tên khoa học khi cột này không mang giá trị NULL.
            entity.HasIndex(e => e.TenKhoaHoc, "UX_CayDuocLieu_TenKhoaHoc")
                .IsUnique()
                .HasFilter("([TenKhoaHoc] IS NOT NULL)");

            // Cấu hình độ dài chuỗi, độ chính xác thời gian và giá trị ngày tạo mặc định theo UTC của SQL Server.
            entity.Property(e => e.BoPhanDung).HasMaxLength(255);
            entity.Property(e => e.NgayCapNhat).HasPrecision(0);
            entity.Property(e => e.NgayTao)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.NguonThamKhao).HasMaxLength(500);
            entity.Property(e => e.TenCay).HasMaxLength(150);
            entity.Property(e => e.TenKhoaHoc).HasMaxLength(255);

            // Khóa ngoại liên kết nhiều cây dược liệu thuộc về một nhóm cây.
            entity.HasOne(d => d.MaNhomNavigation).WithMany(p => p.CayDuocLieus)
                .HasForeignKey(d => d.MaNhom)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CayDuocLieu_NhomCay");
        });

        // === CẤU HÌNH BẢNG CAYVUNGTRONG ===
        modelBuilder.Entity<CayVungTrong>(entity =>
        {
            // Khóa chính phức hợp gồm cặp (MaCay, MaVung).
            entity.HasKey(e => new { e.MaCay, e.MaVung });

            // Ánh xạ tới bảng CayVungTrong trong SQL Server.
            entity.ToTable("CayVungTrong");

            // Chỉ mục tăng tốc truy vấn danh sách cây theo vùng trồng.
            entity.HasIndex(e => e.MaVung, "IX_CayVungTrong_MaVung");

            // Cấu hình kiểu dữ liệu số thập phân cho diện tích trồng và độ dài tối đa cho ghi chú.
            entity.Property(e => e.DienTichTrong).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.GhiChu).HasMaxLength(500);

            // Khóa ngoại liên kết tới bảng CayDuocLieu.
            entity.HasOne(d => d.MaCayNavigation).WithMany(p => p.CayVungTrongs)
                .HasForeignKey(d => d.MaCay)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CayVungTrong_CayDuocLieu");

            // Khóa ngoại liên kết tới bảng VungTrong.
            entity.HasOne(d => d.MaVungNavigation).WithMany(p => p.CayVungTrongs)
                .HasForeignKey(d => d.MaVung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CayVungTrong_VungTrong");
        });

        // === CẤU HÌNH BẢNG CONGDUNGCAY ===
        modelBuilder.Entity<CongDungCay>(entity =>
        {
            // Khóa chính là cột MaCongDung.
            entity.HasKey(e => e.MaCongDung);

            // Ánh xạ tới bảng CongDungCay trong SQL Server.
            entity.ToTable("CongDungCay");

            // Chỉ mục hỗ trợ truy vấn công dụng của các cây theo mã bệnh.
            entity.HasIndex(e => e.MaBenh, "IX_CongDungCay_MaBenh");

            // Ràng buộc duy nhất đảm bảo mỗi cặp (cây, bệnh) chỉ có một bản ghi công dụng.
            entity.HasIndex(e => new { e.MaCay, e.MaBenh }, "UQ_CongDungCay_Cay_Benh").IsUnique();

            // Giới hạn độ dài nguồn tham khảo tối đa 500 ký tự.
            entity.Property(e => e.NguonThamKhao).HasMaxLength(500);

            // Khóa ngoại liên kết tới bảng Benh.
            entity.HasOne(d => d.MaBenhNavigation).WithMany(p => p.CongDungCays)
                .HasForeignKey(d => d.MaBenh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CongDungCay_Benh");

            // Khóa ngoại liên kết tới bảng CayDuocLieu.
            entity.HasOne(d => d.MaCayNavigation).WithMany(p => p.CongDungCays)
                .HasForeignKey(d => d.MaCay)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CongDungCay_CayDuocLieu");
        });

        // === CẤU HÌNH BẢNG NHOMCAY ===
        modelBuilder.Entity<NhomCay>(entity =>
        {
            // Khóa chính là cột MaNhom.
            entity.HasKey(e => e.MaNhom);

            // Ánh xạ tới bảng NhomCay trong SQL Server.
            entity.ToTable("NhomCay");

            // Ràng buộc duy nhất đảm bảo tên nhóm cây không bị trùng.
            entity.HasIndex(e => e.TenNhom, "UQ_NhomCay_TenNhom").IsUnique();

            // Giới hạn độ dài tên nhóm cây tối đa 150 ký tự.
            entity.Property(e => e.TenNhom).HasMaxLength(150);
        });

        // === CẤU HÌNH BẢNG QUYTRINHCANHTAC ===
        modelBuilder.Entity<QuyTrinhCanhTac>(entity =>
        {
            // Khóa chính là cột MaQuyTrinh.
            entity.HasKey(e => e.MaQuyTrinh);

            // Ánh xạ tới bảng QuyTrinhCanhTac trong SQL Server.
            entity.ToTable("QuyTrinhCanhTac");

            // Chỉ mục tăng tốc truy vấn danh sách quy trình theo mã cây.
            entity.HasIndex(e => e.MaCay, "IX_QuyTrinhCanhTac_MaCay");

            // Ràng buộc duy nhất đảm bảo mỗi cây không có hai quy trình trùng tên.
            entity.HasIndex(e => new { e.MaCay, e.TenQuyTrinh }, "UQ_QuyTrinhCanhTac_MaCay_Ten").IsUnique();

            // Giới hạn độ dài tối đa cho mục đích sử dụng, nguồn tham khảo và tên quy trình.
            entity.Property(e => e.MucDichSuDung).HasMaxLength(200);
            entity.Property(e => e.NguonThamKhao).HasMaxLength(500);
            entity.Property(e => e.TenQuyTrinh).HasMaxLength(200);

            // Khóa ngoại liên kết tới bảng CayDuocLieu.
            entity.HasOne(d => d.MaCayNavigation).WithMany(p => p.QuyTrinhCanhTacs)
                .HasForeignKey(d => d.MaCay)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuyTrinhCanhTac_CayDuocLieu");
        });

        // === CẤU HÌNH BẢNG TACDUNGPHU ===
        modelBuilder.Entity<TacDungPhu>(entity =>
        {
            // Khóa chính là cột MaTDP.
            entity.HasKey(e => e.MaTDP);

            // Ánh xạ tới bảng TacDungPhu trong SQL Server.
            entity.ToTable("TacDungPhu");

            // Ràng buộc duy nhất tránh trùng tên tác dụng phụ.
            entity.HasIndex(e => e.TenTDP, "UQ_TacDungPhu_TenTDP").IsUnique();

            // Giới hạn độ dài tối đa cho mức độ và tên tác dụng phụ.
            entity.Property(e => e.MucDo).HasMaxLength(100);
            entity.Property(e => e.TenTDP).HasMaxLength(150);
        });

        // === CẤU HÌNH BẢNG TAIKHOAN ===
        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            // Khóa chính là cột MaTK.
            entity.HasKey(e => e.MaTK);

            // Ánh xạ tới bảng TaiKhoan trong SQL Server.
            entity.ToTable("TaiKhoan");

            // Chỉ mục hỗ trợ lọc tài khoản theo vai trò.
            entity.HasIndex(e => e.MaVaiTro, "IX_TaiKhoan_MaVaiTro");

            // Ràng buộc duy nhất cho tên đăng nhập.
            entity.HasIndex(e => e.TenDN, "UQ_TaiKhoan_TenDN").IsUnique();

            // Chỉ mục lọc duy nhất cho email khi giá trị không phải NULL.
            entity.HasIndex(e => e.Email, "UX_TaiKhoan_Email")
                .IsUnique()
                .HasFilter("([Email] IS NOT NULL)");

            // Cấu hình độ dài các trường thông tin tài khoản và giá trị ngày tạo mặc định UTC.
            entity.Property(e => e.Email).HasMaxLength(254);
            entity.Property(e => e.HoTen).HasMaxLength(150);
            entity.Property(e => e.MatKhauHash).HasMaxLength(500);
            entity.Property(e => e.NgayTao)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.TenDN).HasMaxLength(50);

            // Khóa ngoại liên kết tài khoản với vai trò trong bảng VaiTro.
            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.TaiKhoans)
                .HasForeignKey(d => d.MaVaiTro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TaiKhoan_VaiTro");
        });

        // === CẤU HÌNH BẢNG THANHPHANBAITHUOC ===
        modelBuilder.Entity<ThanhPhanBaiThuoc>(entity =>
        {
            // Khóa chính là cột MaThanhPhan.
            entity.HasKey(e => e.MaThanhPhan);

            // Ánh xạ tới bảng ThanhPhanBaiThuoc trong SQL Server.
            entity.ToTable("ThanhPhanBaiThuoc");

            // Chỉ mục tăng tốc truy vấn các bài thuốc sử dụng một cây dược liệu cụ thể.
            entity.HasIndex(e => e.MaCay, "IX_ThanhPhanBaiThuoc_MaCay");

            // Ràng buộc duy nhất tránh trùng lặp cùng bộ phận của một cây trong cùng bài thuốc.
            entity.HasIndex(e => new { e.MaBaiThuoc, e.MaCay, e.BoPhanDung }, "UQ_ThanhPhanBaiThuoc_Bai_Cay_BoPhan").IsUnique();

            // Cấu hình độ dài chuỗi và kiểu số thập phân cho liều lượng.
            entity.Property(e => e.BoPhanDung).HasMaxLength(100);
            entity.Property(e => e.DonVi).HasMaxLength(50);
            entity.Property(e => e.GhiChu).HasMaxLength(255);
            entity.Property(e => e.LieuLuong).HasColumnType("decimal(12, 3)");

            // Khóa ngoại liên kết tới bảng BaiThuoc.
            entity.HasOne(d => d.MaBaiThuocNavigation).WithMany(p => p.ThanhPhanBaiThuocs)
                .HasForeignKey(d => d.MaBaiThuoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ThanhPhanBaiThuoc_BaiThuoc");

            // Khóa ngoại liên kết tới bảng CayDuocLieu.
            entity.HasOne(d => d.MaCayNavigation).WithMany(p => p.ThanhPhanBaiThuocs)
                .HasForeignKey(d => d.MaCay)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ThanhPhanBaiThuoc_CayDuocLieu");
        });

        // === CẤU HÌNH BẢNG VAITRO ===
        modelBuilder.Entity<VaiTro>(entity =>
        {
            // Khóa chính là cột MaVaiTro (không tự tăng, giá trị được cấp chủ động).
            entity.HasKey(e => e.MaVaiTro);

            // Ánh xạ tới bảng VaiTro trong SQL Server.
            entity.ToTable("VaiTro");

            // Ràng buộc duy nhất cho tên vai trò.
            entity.HasIndex(e => e.TenVaiTro, "UQ_VaiTro_TenVaiTro").IsUnique();

            // Cấu hình không tự sinh giá trị cho MaVaiTro và giới hạn độ dài mô tả, tên vai trò.
            entity.Property(e => e.MaVaiTro).ValueGeneratedNever();
            entity.Property(e => e.MoTa).HasMaxLength(255);
            entity.Property(e => e.TenVaiTro).HasMaxLength(50);
        });

        // === CẤU HÌNH BẢNG VUNGTRONG ===
        modelBuilder.Entity<VungTrong>(entity =>
        {
            // Khóa chính là cột MaVung.
            entity.HasKey(e => e.MaVung);

            // Ánh xạ tới bảng VungTrong trong SQL Server.
            entity.ToTable("VungTrong");

            // Ràng buộc duy nhất đảm bảo tên vùng trồng không trùng lặp.
            entity.HasIndex(e => e.TenVung, "UQ_VungTrong_TenVung").IsUnique();

            // Cấu hình kiểu số tiền/diện tích, độ dài chuỗi và ngày cập nhật số liệu mặc định UTC.
            entity.Property(e => e.ChiPhi).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.DienTich).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.DoanhThu).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NgayCapNhatSoLieu)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.QuyMo).HasMaxLength(100);
            entity.Property(e => e.TenVung).HasMaxLength(200);
        });

        // Gọi phương thức mở rộng partial để bổ sung cấu hình thủ công ngoài mã sinh tự động (nếu có).
        OnModelCreatingPartial(modelBuilder);
    }

    // === ĐIỂM MỞ RỘNG CẤU HÌNH MÔ HÌNH ===
    // Khai báo phương thức partial cho phép lớp mở rộng khác bổ sung cấu hình Fluent API mà không bị ghi đè khi scaffold lại.
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
