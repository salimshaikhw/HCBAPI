using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Panjab_HCB.Models;

namespace Panjab_HCB.Data;

public partial class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Block> Blocks { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Bookingslot> Bookingslots { get; set; }

    public virtual DbSet<Booth> Booths { get; set; }

    public virtual DbSet<Constituency> Constituencies { get; set; }

    public virtual DbSet<Center> Centers { get; set; }

    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<Family> Families { get; set; }

    public virtual DbSet<Familymember> Familymembers { get; set; }

    public virtual DbSet<Holiday> Holidays { get; set; }

    public virtual DbSet<Karyakartum> Karyakarta { get; set; }

    public virtual DbSet<Slotmaster> Slotmasters { get; set; }

    public virtual DbSet<Town> Towns { get; set; }

    public virtual DbSet<Zone> Zones { get; set; }

    public virtual DbSet<TownCscMapping> TownCscMappings { get; set; }
    public virtual DbSet<CscLogin> CscLogins { get; set; } = default!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // This will only be used if no options are provided via DI
            // In production, options should always come from DI
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ensure Identity tables are configured with primary keys
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Block>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("block_pkey");

            entity.ToTable("block");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Constituencynumber).HasColumnName("constituencynumber");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("bookings_pkey");

            entity.ToTable("bookings");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Appointmentdate).HasColumnName("appointmentdate");
            entity.Property(e => e.Familyuid)
                .HasMaxLength(50)
                .HasColumnName("familyuid");
            entity.Property(e => e.Familymemberuid)
                .HasMaxLength(50)
                .HasColumnName("familymemberuid");
            entity.Property(e => e.Bookedby).HasColumnName("bookedby");
            entity.Property(e => e.Bookingdate).HasColumnName("bookingdate");
            entity.Property(e => e.Bookingstatus)
                .HasMaxLength(20)
                .HasColumnName("bookingstatus");
            entity.Property(e => e.Constituencynumber).HasColumnName("constituencynumber");
            entity.Property(e => e.Cscid).HasColumnName("cscid");
            entity.Property(e => e.Slotid).HasColumnName("slotid");
            entity.Property(e => e.Townid).HasColumnName("townid");
            entity.Property(e => e.AcknowledgementNumber)
                .HasMaxLength(100)
                .HasColumnName("acknowledgement_number");
        });

        modelBuilder.Entity<Booth>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("booth_pkey");

            entity.ToTable("booth");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Blocknumber).HasColumnName("blocknumber");
            entity.Property(e => e.Constituencynumber).HasColumnName("constituencynumber");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Number).HasColumnName("number");
        });

        modelBuilder.Entity<Constituency>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("constituency_pkey");

            entity.ToTable("constituency");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Zoneid).HasColumnName("zoneid");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Center>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("csc_pkey");

            entity.ToTable("csc");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CenterUid)
                .HasMaxLength(50)
                .HasColumnName("csc_uid");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasColumnName("address");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Townid).HasColumnName("townid");
            entity.Property(e => e.is_active);

            // Ignore the collection navigation property to prevent EF from creating inverse relationships
            entity.Ignore(e => e.TownCscMappings);
        });

        modelBuilder.Entity<District>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("district_pkey");

            entity.ToTable("district");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.DistrictId)
                .HasMaxLength(10)
                .HasColumnName("district_id");
            entity.Property(e => e.Zoneid).HasColumnName("zoneid");
        });

        modelBuilder.Entity<Family>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("family_pkey");

            entity.ToTable("family");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Contactnumber)
                .HasMaxLength(50)
                .HasColumnName("contactnumber");
            entity.Property(e => e.Familyheadname)
                .HasMaxLength(100)
                .HasColumnName("familyheadname");
            entity.Property(e => e.Familyuid)
                .HasMaxLength(50)
                .HasColumnName("familyuid");
            entity.Property(e => e.Townid).HasColumnName("townid");
            entity.Property(e => e.Voterid)
                .HasMaxLength(50)
                .HasColumnName("voterid");
        });

        modelBuilder.Entity<Familymember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("familymember_pkey");

            entity.ToTable("familymember");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Contactnumber)
                .HasMaxLength(12)
                .HasColumnName("contactnumber");
            entity.Property(e => e.Familymemberuid)
                .HasMaxLength(50)
                .HasColumnName("familymemberuid");
            entity.Property(e => e.Familyuid)
                .HasMaxLength(50)
                .HasColumnName("familyuid");
            entity.Property(e => e.Gender)
                .HasMaxLength(15)
                .HasColumnName("gender");
            entity.Property(e => e.Isfamilyhead).HasColumnName("isfamilyhead");
            entity.Property(e => e.Isminor).HasColumnName("isminor");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Serialnumber).HasColumnName("serialnumber");
            entity.Property(e => e.Memberbookingstatus).HasColumnName("memberbookingstatus");
            entity.Property(e => e.Voterid)
                .HasMaxLength(50)
                .HasColumnName("voterid");
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("holiday_pkey");

            entity.ToTable("holiday");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Constituencynumber).HasColumnName("constituencynumber");
            entity.Property(e => e.Cscid).HasColumnName("cscid");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .HasColumnName("description");
            entity.Property(e => e.Holidaydate).HasColumnName("holidaydate");
            entity.Property(e => e.Isglobal).HasColumnName("isglobal");
            entity.Property(e => e.Slotid).HasColumnName("slotid");
            entity.Property(e => e.Townid).HasColumnName("townid");
        });

        modelBuilder.Entity<Karyakartum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("karyakarta_pkey");

            entity.ToTable("karyakarta");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Assignedtownid)
                .HasMaxLength(100)
                .HasColumnName("assignedtownid");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.Mobilenumber)
                .HasMaxLength(20)
                .HasColumnName("mobilenumber");
        });

        modelBuilder.Entity<Slotmaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("slotmaster_pkey");

            entity.ToTable("slotmaster");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            
        });

        modelBuilder.Entity<Town>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("town_pkey");

            entity.ToTable("town");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Constituencynumber).HasColumnName("constituencynumber");
            entity.Property(e => e.Blocknumber).HasColumnName("blocknumber");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            
            // Ignore the collection navigation property to prevent EF from creating inverse relationships
            entity.Ignore(e => e.TownCscMappings);
        });

        modelBuilder.Entity<Zone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("zone_pkey");

            entity.ToTable("zone");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TownCscMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("town_csc_mapping_pkey");

            entity.ToTable("town_csc_mapping");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Townid).HasColumnName("townid");
            entity.Property(e => e.Cscid).HasColumnName("cscid");

            // Configure relationships
            entity.HasOne(e => e.Town)
                .WithMany()
                .HasForeignKey(e => e.Townid)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_town_csc_mapping_town");

            entity.HasOne(e => e.Center)
                .WithMany()
                .HasForeignKey(e => e.Cscid)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_town_csc_mapping_csc")
                .IsRequired(false);


        });

        modelBuilder.Entity<CscLogin>(entity =>
        {
            entity.HasKey(e => e.CscId).HasName("csclogin_pkey");

            entity.ToTable("csclogin", "public");

            entity.Property(e => e.CscId)
                .HasMaxLength(100)
                .HasColumnName("cscid");

            entity.Property(e => e.MobileNo)
                .HasMaxLength(12)
                .HasColumnName("mobileno");

            entity.Property(e => e.LoginId)
                .HasMaxLength(100)
                .HasColumnName("loginid");

            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("password");

            entity.Property(e => e.IsActive)
                .HasColumnName("isactive");

            entity.Property(e => e.IsFirstTimeUser)
                .HasColumnName("isfirsttimeuser");

            // Optional but recommended:
            // 1) index to speed login lookups
            entity.HasIndex(e => e.LoginId).HasDatabaseName("idx_csclogin_loginid");

            // 2) enforce loginid == cscid at the DB level
            entity.HasCheckConstraint("chk_csclogin_loginid_eq_cscid", "loginid = cscid");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
