using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using APPRPOE.Models;

#nullable disable

namespace APPRPOE.Models
{
    public partial class APPRPOENikitaContext : DbContext
    {
        public APPRPOENikitaContext()
        {
        }

        public APPRPOENikitaContext(DbContextOptions<APPRPOENikitaContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ApprAdmin> ApprAdmins { get; set; }
        public virtual DbSet<ApprCategory> ApprCategories { get; set; }
        public virtual DbSet<ApprDisaster> ApprDisasters { get; set; }
        public virtual DbSet<ApprGoodsDonation> ApprGoodsDonations { get; set; }
        public virtual DbSet<ApprMonetaryDonation> ApprMonetaryDonations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=tcp:apprpoenikita.database.windows.net,1433;Initial Catalog=APPRPOENikita;Persist Security Info=False;User ID=nikitadavids;Password=Liftmeet72;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<ApprAdmin>(entity =>
            {
                entity.HasKey(e => e.Username)
                    .HasName("PK__apprAdmi__F3DBC57333483CB8");

                entity.ToTable("apprAdmin");

                entity.Property(e => e.Username)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("password");
            });

            modelBuilder.Entity<ApprCategory>(entity =>
            {
                entity.HasKey(e => e.CategoriesId)
                    .HasName("PK__apprCate__52A97118FA2421BD");

                entity.ToTable("apprCategories");

                entity.Property(e => e.CategoriesId).HasColumnName("categoriesID");

                entity.Property(e => e.CategoryNames)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("categoryNames");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("username");
            });

            modelBuilder.Entity<ApprDisaster>(entity =>
            {
                entity.HasKey(e => e.DisasterId)
                    .HasName("PK__apprDisa__8FE4489446F9C474");

                entity.ToTable("apprDisaster");

                entity.Property(e => e.DisasterId).HasColumnName("disasterID");
                entity.Property(e => e.nameOfDisaster)
                  .IsRequired()
                  .HasMaxLength(100)
                  .IsUnicode(false)
                  .HasColumnName("nameOfDisaster");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("description");

                entity.Property(e => e.EndDate)
                    .HasColumnType("date")
                    .HasColumnName("endDate");

                entity.Property(e => e.Location)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("location");

                entity.Property(e => e.StartDate)
                    .HasColumnType("date")
                    .HasColumnName("startDate");

                entity.Property(e => e.status)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("status");
                entity.Property(e => e.allocatedGoods)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("allocatedGoods");
                entity.Property(e => e.allocatedMoney)
                   .IsRequired()
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("allocatedMoney");
            });


            modelBuilder.Entity<ApprGoodsDonation>(entity =>
            {
                entity.HasKey(e => e.GoodsId)
                    .HasName("PK__apprGood__110ED9D237A4B032");

                entity.ToTable("apprGoodsDonations");

                entity.Property(e => e.GoodsId).HasColumnName("goodsID");

                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("category");

                entity.Property(e => e.Date)
                    .HasColumnType("date")
                    .HasColumnName("date");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("description");

                entity.Property(e => e.FullName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("fullName");

                entity.Property(e => e.NumberOfItems).HasColumnName("numberofitems");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("username");
            });

            modelBuilder.Entity<ApprMonetaryDonation>(entity =>
            {
                entity.HasKey(e => e.DonationId)
                    .HasName("PK__apprMone__F7F4F433DF10D5DA");

                entity.ToTable("apprMonetaryDonations");

                entity.Property(e => e.DonationId).HasColumnName("donationID");

                entity.Property(e => e.Amount).HasColumnName("amount");

                entity.Property(e => e.Date)
                    .HasColumnType("date")
                    .HasColumnName("date");

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("full_Name");

                entity.Property(e => e.totalmonetary)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("totalmonetary");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

        public DbSet<APPRPOE.Models.ApprAllocateMoney> ApprAllocateMoney { get; set; }

        public DbSet<APPRPOE.Models.ApprAllocateGoods> ApprAllocateGoods { get; set; }

        public DbSet<APPRPOE.Models.ApprAllocateInventory> ApprAllocateInventory { get; set; }

        public DbSet<APPRPOE.Models.ApprInventory> ApprInventory { get; set; }
    }
}
