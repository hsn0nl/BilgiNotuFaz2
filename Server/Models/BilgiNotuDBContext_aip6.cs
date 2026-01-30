
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using KurumsalBilgiNotu.Shared.Models;

namespace KurumsalBilgiNotu.Server.Models
{
    public partial class BilgiNotuDBContext_aip6 : DbContext
    {
        public BilgiNotuDBContext_aip6()
        {
        }

        public BilgiNotuDBContext_aip6(DbContextOptions<BilgiNotuDBContext_aip6> options)
            : base(options)
        {
        }

        public virtual DbSet<Amirlikler_aip6> Amirliklers { get; set; } = null!;
        public virtual DbSet<BaslikTanimlari_aip6> BaslikTanimlaris { get; set; } = null!;
        public virtual DbSet<BilgiNotlari_aip6> BilgiNotlaris { get; set; } = null!;
        public virtual DbSet<DaireBaskanliklari_aip6> DaireBaskanliklaris { get; set; } = null!;
        public virtual DbSet<Gelismeler_aip6> Gelismelers { get; set; } = null!;
        public virtual DbSet<MudurYardimciliklari_aip6> MudurYardimciliklaris { get; set; } = null!;
        public virtual DbSet<Mudurlukler_aip6> Mudurluklers { get; set; } = null!;
        public virtual DbSet<NotAtamalar_aip6> NotAtamalars { get; set; } = null!;
        public virtual DbSet<Personel_aip6> Personellers { get; set; } = null!;
        public virtual DbSet<Roller_aip6> Rollers { get; set; } = null!;
        public virtual DbSet<Yetkiler_aip6> Yetkilers { get; set; } = null!;
        public virtual DbSet<PersonelYetkileri_aip6> PersonelYetkileris { get; set; } = null!;
        public virtual DbSet<GelismeGecmisi_aip6> GelismeGecmisis { get; set; } = null!;
        public virtual DbSet<RaporTaslaklari_aip6> RaporTaslaklaris { get; set; } = null!;
        public virtual DbSet<RaporSablonlari_aip6> RaporSablonlaris { get; set; } = null!;
        public virtual DbSet<GelismeOkunduBilgisi_aip6> GelismeOkunduBilgisis { get; set; } = null!;
        public virtual DbSet<YoneticiNotlari_aip6> YoneticiNotlaris { get; set; } = null!;
        public virtual DbSet<KurumsalBilgiNotu.Shared.Models.ArsivBelgeleri_aip6> ArsivBelgeleris { get; set; } = null!;


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseNpgsql("Host=localhost;Database=BilgiNotuDB;Username=postgres;Password=12345");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Enum Tanımları (Zaten vardı, koruyoruz)
            modelBuilder.HasPostgresEnum("birim_tipi", new[] { "daire_baskanligi", "mudurluk", "amirlik" })
                .HasPostgresEnum("rol_tipi", new[] { "daire_baskani", "mudur", "mudur_yardimcisi", "amir", "memur" });

            // 2. Amirlikler
            modelBuilder.Entity<Amirlikler_aip6>(entity =>
            {
                entity.Property(e => e.AktifMi).HasDefaultValueSql("true");

                entity.HasOne(d => d.MudurYardimciligi)
                    .WithMany(p => p.Amirliklers)
                    .HasForeignKey(d => d.MudurYardimciligiId)
                    .HasConstraintName("amirlikler_mudur_yardimciligi_id_fkey");
            });

            // 3. Başlık Tanımları
            modelBuilder.Entity<BaslikTanimlari_aip6>(entity =>
            {
                entity.Property(e => e.AktifMi).HasDefaultValueSql("true");
            });

            // 4. Bilgi Notları
            modelBuilder.Entity<BilgiNotlari_aip6>(entity =>
            {
                entity.Property(e => e.Durum).HasDefaultValueSql("'Aktif'::character varying");
                entity.Property(e => e.Tarih).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(d => d.Baslik)
                    .WithMany(p => p.BilgiNotlaris)
                    .HasForeignKey(d => d.BaslikId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("bilgi_notlari_baslik_id_fkey");

                entity.HasOne(d => d.OlusturanPersonel)
                    .WithMany(p => p.BilgiNotlaris)
                    .HasForeignKey(d => d.OlusturanPersonelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("bilgi_notlari_olusturan_personel_id_fkey");
            });

            // 5. Daire Başkanlıkları
            modelBuilder.Entity<DaireBaskanliklari_aip6>(entity =>
            {
                entity.Property(e => e.AktifMi).HasDefaultValueSql("true");
            });

            // 6. Gelişmeler
            modelBuilder.Entity<Gelismeler_aip6>(entity =>
            {
                entity.Property(e => e.Tarih).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(d => d.BilgiNotu)
                    .WithMany(p => p.Gelismelers)
                    .HasForeignKey(d => d.BilgiNotuId)
                    .HasConstraintName("gelismeler_bilgi_notu_id_fkey");

                entity.HasOne(d => d.EkleyenPersonel)
                    .WithMany(p => p.Gelismelers)
                    .HasForeignKey(d => d.EkleyenPersonelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("gelismeler_ekleyen_personel_id_fkey");
            });

            // 7. Müdür Yardımcılıkları
            modelBuilder.Entity<MudurYardimciliklari_aip6>(entity =>
            {
                entity.Property(e => e.AktifMi).HasDefaultValueSql("true");

                entity.HasOne(d => d.Mudurluk)
                    .WithMany(p => p.MudurYardimciliklaris)
                    .HasForeignKey(d => d.MudurlukId)
                    .HasConstraintName("mudur_yardimciliklari_mudurluk_id_fkey");
            });

            // 8. Müdürlükler
            modelBuilder.Entity<Mudurlukler_aip6>(entity =>
            {
                entity.Property(e => e.AktifMi).HasDefaultValueSql("true");

                entity.HasOne(d => d.DaireBaskanligi)
                    .WithMany(p => p.Mudurluklers)
                    .HasForeignKey(d => d.DaireBaskanligiId)
                    .HasConstraintName("mudurlukler_daire_baskanligi_id_fkey");
            });

            // 9. Not Atamalar
            modelBuilder.Entity<NotAtamalar_aip6>(entity =>
            {
                entity.Property(e => e.AtanmaTarihi).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.OkunduMu).HasDefaultValueSql("false");

                entity.HasOne(d => d.BilgiNotu)
                    .WithMany(p => p.NotAtamalars)
                    .HasForeignKey(d => d.BilgiNotuId)
                    .HasConstraintName("not_atamalar_bilgi_notu_id_fkey");

                entity.HasOne(d => d.HedefPersonel)
                    .WithMany(p => p.NotAtamalars)
                    .HasForeignKey(d => d.HedefPersonelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("not_atamalar_hedef_personel_id_fkey");

                entity.Property(e => e.OkunmaTarihi)
                    .HasColumnName("okunma_tarihi"); // <--- YENİ
            });

            // 10. Personeller (GÜNCELLENMİŞ HALİ)
            modelBuilder.Entity<Personel_aip6>(entity =>
            {
                // Tablo adı eşleşmesi
                entity.ToTable("personeller");

                // Kolon eşleşmeleri (HATA BURADAN ÇIKIYORDU)
                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.AktifMi)
                      .HasColumnName("aktif_mi") // <--- İŞTE ÇÖZÜM BU SATIR
                      .HasDefaultValueSql("true");

                entity.Property(e => e.AdSoyad).HasColumnName("ad_soyad");
                entity.Property(e => e.SicilNo).HasColumnName("sicil_no");
                entity.Property(e => e.Email).HasColumnName("email");

                entity.Property(e => e.SifreHash)
                      .HasColumnName("sifre_hash")
                      .HasDefaultValueSql("'12345'::character varying");

                entity.Property(e => e.AmirlikId).HasColumnName("amirlik_id");
                entity.Property(e => e.RolId).HasColumnName("rol_id");

                // İlişkiler (Zaten vardı)
                entity.HasOne(d => d.Amirlik)
                    .WithMany(p => p.Personellers)
                    .HasForeignKey(d => d.AmirlikId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("personeller_amirlik_id_fkey");

                entity.HasOne(d => d.Rol)
                    .WithMany(p => p.Personellers)
                    .HasForeignKey(d => d.RolId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("personeller_rol_id_fkey");
            });

            // 11. Roller (BURAYI GÜNCELLEDİK!)
            modelBuilder.Entity<Roller_aip6>(entity =>
            {
                // *** KRİTİK EKLEME: Kod alanının Enum olduğunu belirtiyoruz ***
                entity.Property(e => e.Kod)
                      .HasColumnName("kod")
                      .HasColumnType("rol_tipi"); // PostgreSQL Enum Tipi
                                                  
                // *************************************************************

                entity.HasMany(d => d.Yetkis)
                    .WithMany(p => p.Rols)
                    .UsingEntity<Dictionary<string, object>>(
                        "RolYetkileri",
                        l => l.HasOne<Yetkiler_aip6>().WithMany().HasForeignKey("YetkiId").HasConstraintName("rol_yetkileri_yetki_id_fkey"),
                        r => r.HasOne<Roller_aip6>().WithMany().HasForeignKey("RolId").HasConstraintName("rol_yetkileri_rol_id_fkey"),
                        j =>
                        {
                            j.HasKey("RolId", "YetkiId").HasName("rol_yetkileri_pkey");
                            j.ToTable("rol_yetkileri");
                            j.IndexerProperty<int>("RolId").HasColumnName("rol_id");
                            j.IndexerProperty<int>("YetkiId").HasColumnName("yetki_id");
                        });
            });

            // 12. Gelişme Geçmişi (YENİ)
            modelBuilder.Entity<GelismeGecmisi_aip6>(entity =>
            {
                entity.Property(e => e.DegisiklikTarihi).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(d => d.Gelisme)
                    .WithMany(p => p.GecmisKayitlari)
                    .HasForeignKey(d => d.GelismeId)
                    .HasConstraintName("gelisme_gecmisi_gelisme_id_fkey");

                entity.HasOne(d => d.DegistirenPersonel)
                    .WithMany() // Personel tarafında listeye gerek yok
                    .HasForeignKey(d => d.DegistirenPersonelId)
                    .HasConstraintName("gelisme_gecmisi_degistiren_personel_id_fkey");
            });

            //------------------------------------------------------------------------------------
            
            modelBuilder.Entity<RaporTaslaklari_aip6>(entity =>
            {
                entity.ToTable("rapor_taslaklari");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.BilgiNotuId).HasColumnName("bilgi_notu_id");
                entity.Property(e => e.OlusturanPersonelId).HasColumnName("olusturan_personel_id");
                entity.Property(e => e.Baslik).HasColumnName("baslik").HasMaxLength(200);
                entity.Property(e => e.IcerikHtml).HasColumnName("icerik_html");

                // Tarih alanları için default değer ataması
                entity.Property(e => e.OlusturulmaTarihi)
                      .HasColumnName("olusturulma_tarihi")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.GuncellenmeTarihi)
                      .HasColumnName("guncellenme_tarihi")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // İlişkileri Tanımla (Foreign Key)
                entity.HasOne(d => d.BilgiNotu)
                    .WithMany()
                    .HasForeignKey(d => d.BilgiNotuId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("fk_taslak_bilgi_notu");

                entity.HasOne(d => d.OlusturanPersonel)
                    .WithMany()
                    .HasForeignKey(d => d.OlusturanPersonelId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("fk_taslak_personel");
            });

            modelBuilder.Entity<RaporSablonlari_aip6>(entity =>
            {
                entity.ToTable("rapor_sablonlari");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Ad).HasColumnName("ad");
                entity.Property(e => e.IcerikHtml).HasColumnName("icerik_html");
                entity.Property(e => e.VarsayilanMi).HasColumnName("varsayilan_mi");
                entity.Property(e => e.OlusturanPersonelId).HasColumnName("olusturan_personel_id");
                entity.Property(e => e.OlusturulmaTarihi).HasColumnName("olusturulma_tarihi").HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<GelismeOkunduBilgisi_aip6>(entity =>
            {
                entity.ToTable("gelisme_okundu_bilgisi");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.GelismeId).HasColumnName("gelisme_id");
                entity.Property(e => e.PersonelId).HasColumnName("personel_id");
                entity.Property(e => e.OkunduMu).HasColumnName("okundu_mu");
                entity.Property(e => e.OkunmaTarihi).HasColumnName("okunma_tarihi");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
