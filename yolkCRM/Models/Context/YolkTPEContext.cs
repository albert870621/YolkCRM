using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using yolkCRM.Models.POCO;

namespace yolkCRM.Models.Context;

public partial class YolkTPEContext : DbContext
{
    public YolkTPEContext()
    {
    }

    public YolkTPEContext(DbContextOptions<YolkTPEContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<AccountLog> AccountLogs { get; set; }

    public virtual DbSet<BusinessType> BusinessTypes { get; set; }

    public virtual DbSet<County> Counties { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<PaymentType> PaymentTypes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Township> Townships { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.PkUserId);

            entity.ToTable("Account");

            entity.Property(e => e.PkUserId)
                //.HasDefaultValueSql("(newid())")
                .HasColumnName("PK_UserId");
            entity.Property(e => e.CreateTime)
                //.HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FkRole).HasColumnName("FK_Role");
            entity.Property(e => e.PW)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.UpdateTime).HasColumnType("datetime");
            entity.Property(e => e.UserName).HasMaxLength(30);

            entity.HasOne(d => d.FkRoleNavigation).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.FkRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Account_Role");
        });

        modelBuilder.Entity<AccountLog>(entity =>
        {
            entity.HasKey(e => e.PkLogId);

            entity.ToTable("AccountLog");

            entity.Property(e => e.PkLogId)
                //.HasDefaultValueSql("(newid())")
                .HasColumnName("PK_LogId");
            entity.Property(e => e.FkUserId).HasColumnName("FK_UserId");
            entity.Property(e => e.Ip)
                .HasMaxLength(20)
                .HasColumnName("IP");
            entity.Property(e => e.LastLoginTime).HasColumnType("datetime");

            entity.HasOne(d => d.FkUser).WithMany(p => p.AccountLogs)
                .HasForeignKey(d => d.FkUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountLog_Account");
        });

        modelBuilder.Entity<BusinessType>(entity =>
        {
            entity.HasKey(e => e.PkBussinessType);

            entity.ToTable("BusinessType");

            entity.Property(e => e.PkBussinessType).HasColumnName("PK_BussinessType");
            entity.Property(e => e.Memo).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(30);
        });

        modelBuilder.Entity<County>(entity =>
        {
            entity.HasKey(e => e.PkCounty);

            entity.ToTable("County");

            entity.Property(e => e.PkCounty)
                //.HasDefaultValueSql("(newid())")
                .HasColumnName("PK_County");
            entity.Property(e => e.CountyId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("縣市代碼");
            entity.Property(e => e.CountyName)
                .HasMaxLength(50)
                .HasComment("縣市名稱");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.PK_CustomerId);

            entity.ToTable("Customer");

            entity.Property(e => e.PK_CustomerId).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(50);
            entity.Property(e => e.Contactor).HasMaxLength(10);
            entity.Property(e => e.Memo).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Sales)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<PaymentType>(entity =>
        {
            entity.HasKey(e => e.PkPaymentType);

            entity.ToTable("PaymentType");

            entity.Property(e => e.PkPaymentType)
                .ValueGeneratedNever()
                .HasColumnName("PK_PaymentType");
            entity.Property(e => e.Name).HasMaxLength(10);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.PkRole);

            entity.ToTable("Role");

            entity.Property(e => e.PkRole)
                //.HasDefaultValueSql("(newid())")
                .HasColumnName("PK_Role");
            entity.Property(e => e.CreateTime)
                //.HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UpdateTime)
                //.HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ZhName).HasMaxLength(15);
        });

        modelBuilder.Entity<Township>(entity =>
        {
            entity.HasKey(e => e.PkTownship);

            entity.ToTable("Township");

            entity.Property(e => e.PkTownship)
                //.HasDefaultValueSql("(newid())")
                .HasColumnName("PK_Township");
            entity.Property(e => e.FkCounty).HasColumnName("FK_County");
            entity.Property(e => e.TownName).HasMaxLength(50);
            entity.Property(e => e.TownshipId)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.FkCountyNavigation).WithMany(p => p.Townships)
                .HasForeignKey(d => d.FkCounty)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Township_County");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
