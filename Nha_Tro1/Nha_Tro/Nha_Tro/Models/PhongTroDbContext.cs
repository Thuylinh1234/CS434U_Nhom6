using System.Collections.Generic;
using System.Data.Entity;

namespace Nha_Tro.Models
{
    public class PhongTroDbContext : DbContext
    {
        public PhongTroDbContext() : base("DefaultConnection") { }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<ThanhVien> ThanhViens { get; set; }
        public DbSet<ChuNhaTro> ChuNhaTros { get; set; }
        public DbSet<QuanTriVien> QuanTriViens { get; set; }
        public DbSet<PhongTro> PhongTros { get; set; }
        public DbSet<DatPhong> DatPhongs { get; set; }

        public DbSet<HinhAnhPhongTro> HinhAnhPhongTros { get; set; }

        public DbSet<BaiDang> BaiDang { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.PluralizingTableNameConvention>();
        }


        
    }

}
