
using Microsoft.EntityFrameworkCore;
using NovaBank.Models;

namespace NovaBank.Data;

public class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options)
        : base(options)
    {
    }

    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BankAccount>(entity =>
        {
            entity.ToTable("TaiKhoanNganHang", "dbo");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("AccountId");

            entity.Property(e => e.AccountNumber)
                .HasColumnName("SoTaiKhoan")
                .HasMaxLength(50)
                .IsRequired();
            
            entity.Property(e => e.HolderName)
                .HasColumnName("HoTen")
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(e => e.AccountHolderName)
                .HasColumnName("TenChuTaiKhoan")
                .HasMaxLength(200)
                .IsRequired();
            
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Phone)
                .HasColumnName("SoDienThoai")
                .HasMaxLength(20);

            entity.Property(e => e.Username)
                .HasColumnName("UserName")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Password)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.Role)
                .HasColumnName("VaiTro")
                .HasMaxLength(20);

            entity.Property(e => e.Balance)
                .HasColumnName("SoDuKhaDung")
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.AccountTier)
                .HasColumnName("HangTaiKhoan")
                .HasMaxLength(20);

            entity.Property(e => e.Status)
                .HasColumnName("TrangThai")
                .HasMaxLength(20);

            entity.Property(e => e.DailyTransferLimit)
                .HasColumnName("HanMucNgay")
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("NgayTao")
                .HasColumnType("datetime2(0)");

            entity.Property(e => e.MoneyCareLinkCode)
                .HasColumnName("MaLienKetNhanh")
                .HasMaxLength(50);
            
            entity.Property(e => e.MoneyCareUserId)
                .HasColumnName("MoneyCareUserId");
                
            // Các trường chưa có trong database:
            // Sẽ bổ sung cột SQL trước khi ánh xạ chúng.
            entity.Ignore(e => e.DateOfBirth);
            entity.Ignore(e => e.Gender);
            entity.Ignore(e => e.Address);
            entity.Ignore(e => e.IdentityNumber);
            entity.Ignore(e => e.KycStatus);

            // Thông tin thẻ và trạng thái liên kết nằm ở bảng riêng.
            entity.Ignore(e => e.CardNumber);
            entity.Ignore(e => e.CardExpiry);
            entity.Ignore(e => e.CardCvv);
            entity.Ignore(e => e.CardFrozen);
            entity.Ignore(e => e.LinkedMoneyCare);
            entity.Ignore(e => e.MoneyCareEmail);

            // Thuộc tính chỉ dùng để hiển thị.
            entity.Ignore(e => e.MaskedCardNumber);
            entity.Ignore(e => e.FormattedCardNumber);
        });
    }
}
